using Microsoft.JSInterop;

namespace VideoWebPlayer.Extensions;

/// <summary>
/// Helpers for calling into JavaScript interop without crashing when the Blazor Server circuit
/// has already been torn down (e.g. the browser tab was closed or navigated away while the call
/// was still in flight).
/// </summary>
public static class JSRuntimeExtensions
{
    /// <summary>
    /// Calls <c>IJSRuntime.InvokeVoidAsync</c> and swallows
    /// <see cref="JSDisconnectedException"/> if the circuit was torn down before the call arrived.
    /// </summary>
    /// <param name="js">The JS runtime to invoke on.</param>
    /// <param name="identifier">The identifier of the JavaScript function to invoke.</param>
    /// <param name="args">The arguments to pass to the JavaScript function.</param>
    public static async Task InvokeVoidIgnoringDisconnectAsync(this IJSRuntime js, string identifier, params object?[] args)
    {
        try
        {
            await js.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // Circuit wurde beendet, bevor der Aufruf ankam – nichts zu tun.
        }
    }

    /// <summary>
    /// Calls <c>IJSRuntime.InvokeAsync&lt;TValue&gt;</c> and returns
    /// <c>default</c> if the circuit was torn down before the call arrived, instead of letting
    /// <see cref="JSDisconnectedException"/> propagate.
    /// </summary>
    /// <typeparam name="TValue">The expected return type of the JavaScript function.</typeparam>
    /// <param name="js">The JS runtime to invoke on.</param>
    /// <param name="identifier">The identifier of the JavaScript function to invoke.</param>
    /// <param name="args">The arguments to pass to the JavaScript function.</param>
    /// <returns>The JavaScript function's result, or <c>default</c> if the circuit was already gone.</returns>
    public static async Task<TValue?> InvokeIgnoringDisconnectAsync<TValue>(this IJSRuntime js, string identifier, params object?[] args)
    {
        try
        {
            return await js.InvokeAsync<TValue>(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // Circuit wurde beendet, bevor der Aufruf ankam – nichts zu tun.
            return default;
        }
    }
}
