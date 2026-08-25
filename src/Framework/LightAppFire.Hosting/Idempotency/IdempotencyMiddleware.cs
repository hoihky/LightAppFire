using System.Text;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Abstractions.Idempotency;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting.Idempotency;

/// <summary>
/// Replays stored HTTP responses for duplicate POST requests carrying an idempotency key.
/// </summary>
public sealed class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IdempotencyOptions _options;

    /// <summary>Creates the middleware.</summary>
    public IdempotencyMiddleware(RequestDelegate next, IOptions<LightAppFireOptions> options)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _options = options.Value.Idempotency;
    }

    /// <summary>Processes the HTTP request.</summary>
    public async Task InvokeAsync(HttpContext context, IIdempotencyStore store)
    {
        if (!_options.Enabled || !HttpMethods.IsPost(context.Request.Method))
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        if (!context.Request.Headers.TryGetValue(_options.HeaderName, out var keyValues)
            || string.IsNullOrWhiteSpace(keyValues.ToString()))
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        var idempotencyKey = BuildStorageKey(context, keyValues.ToString());

        var existing = await store.GetAsync(idempotencyKey, context.RequestAborted).ConfigureAwait(false);
        if (existing is not null)
        {
            await WriteStoredResponseAsync(context, existing).ConfigureAwait(false);
            return;
        }

        var originalBody = context.Response.Body;
        await using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        try
        {
            await _next(context).ConfigureAwait(false);

            buffer.Position = 0;
            var bodyBytes = buffer.ToArray();

            if (context.Response.StatusCode is >= 200 and < 300)
            {
                var record = new IdempotencyRecord(
                    context.Response.StatusCode,
                    context.Response.ContentType,
                    bodyBytes);

                await store.StoreAsync(
                    idempotencyKey,
                    record,
                    TimeSpan.FromSeconds(_options.RetentionSeconds),
                    context.RequestAborted).ConfigureAwait(false);
            }

            buffer.Position = 0;
            await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }

    private static string BuildStorageKey(HttpContext context, string clientKey) =>
        $"{context.Request.Method}:{context.Request.Path}:{clientKey}";

    private static async Task WriteStoredResponseAsync(HttpContext context, IdempotencyRecord record)
    {
        context.Response.StatusCode = record.StatusCode;

        if (!string.IsNullOrWhiteSpace(record.ContentType))
            context.Response.ContentType = record.ContentType;

        if (record.Body.Length > 0)
            await context.Response.Body.WriteAsync(record.Body, context.RequestAborted).ConfigureAwait(false);
    }
}
