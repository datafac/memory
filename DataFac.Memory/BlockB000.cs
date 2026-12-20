using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace DataFac.Memory;

[StructLayout(LayoutKind.Explicit, Size = 1)]
public struct BlockB000 : IMemBlock, IEquatable<BlockB000>
{
    private const int Size = 0;
#if NET5_0_OR_GREATER
    /// <inheritdoc/>
    public static int BlockTypeSize() => Size;
#endif
    public int BlockSize => Size;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(BlockB000 other) => true;
    public override bool Equals(object? obj) => obj is BlockB000 other && Equals(other);
    public override int GetHashCode() => 0;
    public static bool operator ==(BlockB000 left, BlockB000 right) => left.Equals(right);
    public static bool operator !=(BlockB000 left, BlockB000 right) => !left.Equals(right);

    public bool IsEmpty => true;
    public bool TryRead(ReadOnlySequence<byte> source) => true;
    public bool TryRead(ReadOnlySpan<byte> source) => true;
    public bool TryWrite(Span<byte> target) => true;
    public void WriteTo(Span<byte> target) { }
    public void WriteTo(int start, int length, Span<byte> target) { }
    public string ToBase64String(Base64FormattingOptions options = Base64FormattingOptions.None) => Convert.ToBase64String(Array.Empty<byte>(), options);
    public string ToBase64String(int start, int length, Base64FormattingOptions options = Base64FormattingOptions.None) => Convert.ToBase64String(Array.Empty<byte>(), options);
    public byte[] ToByteArray() => Array.Empty<byte>();
    public byte[] ToByteArray(int start, int length) => Array.Empty<byte>();
}
