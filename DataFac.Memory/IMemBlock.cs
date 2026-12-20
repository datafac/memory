using System;
using System.Buffers;
using System.Collections.Generic;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace DataFac.Memory;

public interface IMemBlock
{
#if NET5_0_OR_GREATER
    /// <summary>
    /// Returns the size of the block type in bytes. For earlier versions of .NET you can
    /// use the BlockSize property.
    /// </summary>
    static abstract int BlockTypeSize();
#endif
    /// <summary>
    /// Returns the size of the block instance in bytes.
    /// </summary>
    int BlockSize { get; }
    bool IsEmpty { get; }
    bool TryRead(ReadOnlySpan<byte> source);
    bool TryRead(ReadOnlySequence<byte> source);
    bool TryWrite(Span<byte> target);
    void WriteTo(Span<byte> target);
    void WriteTo(int start, int length, Span<byte> target);
    string ToBase64String(Base64FormattingOptions options = Base64FormattingOptions.None);
    string ToBase64String(int start, int length, Base64FormattingOptions options = Base64FormattingOptions.None);
    byte[] ToByteArray();
    byte[] ToByteArray(int start, int length);
}
