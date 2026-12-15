using System;
using System.Runtime.CompilerServices;
using System.Text;

#pragma warning disable CA1707 // Identifiers should not contain underscores

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace DataFac.Memory;

public sealed class Codec_String_NE : ISpanCodec<String?>
{
    private const int MaxBufferSize = byte.MaxValue + 1;
    private const int MaxEncodeSize = byte.MaxValue - 1;

    /// <inheritdoc />
    public static String? ReadFromSpan(ReadOnlySpan<byte> source)
    {
        if (source.Length == 0) return null;
        int length = source[0] - 1;
        if (length == -1) return null;
        if (length == 0) return string.Empty;
#if NET5_0_OR_GREATER
        return Encoding.UTF8.GetString(source.Slice(1, length));
#else
        return Encoding.UTF8.GetString(source.Slice(1, length).ToArray()); // required alloc
#endif
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowBufferTooLargeException(string paramName)
    {
        throw new ArgumentOutOfRangeException(paramName, $"Length must be <= {MaxBufferSize} bytes.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowEncodedTooLargeException(string paramName)
    {
        throw new ArgumentOutOfRangeException(paramName, $"Encoded value must be <= {MaxEncodeSize} bytes.");
    }

    /// <summary>
    /// Encodes a string value as UTF8 bytes to a buffer.
    /// </summary>
    /// <remarks>The span is cleared before use. Empty strings write a value marker of 1; non-empty strings
    /// are UTF-8 encoded after a length marker.</remarks>
    /// <param name="target">The buffer to receive the encoded value.</param>
    /// <param name="value">The string to encode.</param>
    public static void WriteToSpan(Span<byte> target, in String? value)
    {
        if (target.Length > MaxBufferSize) ThrowBufferTooLargeException(nameof(target));
        target.Clear();
        if (value is null) return;
        if (value.Length == 0)
        {
            target[0] = 1;
        }
        else
        {
#if NET5_0_OR_GREATER
            int writableLength = (target.Length - 1) > MaxEncodeSize ? MaxEncodeSize : target.Length - 1;
            int length = Encoding.UTF8.GetBytes(value, target.Slice(1, writableLength));
            target[0] = (byte)(length + 1);
#else
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            int length = bytes.Length;
            if (length > MaxEncodeSize) ThrowEncodedTooLargeException(nameof(value));
            bytes.AsSpan().CopyTo(target.Slice(1));
            target[0] = (byte)(length + 1);
#endif
        }
    }
}
