using System;
using System.Runtime.CompilerServices;

namespace DataFac.Memory;

/// <summary>
/// Represents a 16-bit unsigned integer that provides methods for querying and manipulating individual bits in an
/// immutable manner.
/// </summary>
/// <remarks>This struct is immutable; all operations that modify bits return a new instance. Bit indices
/// are zero-based and must be in the range 0 to 15, inclusive. Attempting to access or modify a bit outside this
/// range will result in an ArgumentOutOfRangeException. Bits16 is useful for scenarios where efficient, type-safe
/// bit manipulation is required, such as flags, masks, or low-level protocol handling.</remarks>
public readonly struct Bits16 : IEquatable<Bits16>
{
    private readonly UInt16 _data;

    /// <summary>
    /// Bits data stored as a 16-bit unsigned integer. Each bit can be accessed or modified using the GetBit and SetBit methods.
    /// </summary>
    public UInt16 Data => _data;

    /// <summary>
    /// Constructs an instance from an 16-bit unsigned integer.
    /// </summary>
    /// <param name="data"></param>
    public Bits16(UInt16 data) => _data = data;

    /// <inheritdoc />
    public bool Equals(Bits16 other) => _data == other._data;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Bits16 other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(_data);

    /// <inheritdoc />
    public override string ToString() => $"0x{_data:X4}"; // 16 bits as hex

    /// <inheritdoc />
    public static bool operator ==(Bits16 left, Bits16 right) => left.Equals(right);

    /// <inheritdoc />
    public static bool operator !=(Bits16 left, Bits16 right) => !left.Equals(right);

    /// <summary>
    /// Returns the value of the bit at the specified index. Bit indices are zero-based, 
    /// with 0 representing the least significant bit and 15 representing the most significant bit.
    /// </summary>
    /// <param name="index"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool GetBit(int index)
    {
        index &= 0x0F; // Ensure index is within 0-15
        UInt16 mask = (UInt16)(1u << index);
        return (_data & mask) != 0;
    }

    /// <summary>
    /// Sets the bit at the specified index to the specified value. Bit indices are zero-based, 
    /// with 0 representing the least significant bit and 15 representing the most significant bit.
    /// </summary>
    /// <param name="index"></param>
    /// <param name="value"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bits16 SetBit(int index, bool value)
    {
        index &= 0x0F; // Ensure index is within 0-15
        UInt16 mask = (UInt16)(1u << index);
        UInt16 newData = value ? (UInt16)(_data | mask) : (UInt16)(_data & ~mask);
        return new Bits16(newData);
    }
}
