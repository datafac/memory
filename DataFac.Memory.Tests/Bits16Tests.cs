using Shouldly;
using System;
using Xunit;

namespace DataFac.Memory.Tests;

public class Bits16Tests
{
    [Theory]
    [InlineData(default(UInt16), "0x0000")]
    [InlineData(1, "0x0001")]
    [InlineData(UInt16.MaxValue, "0xFFFF")]
    public void InitBits(UInt16 data, string expected)
    {
        Bits16 bits = new Bits16(data);
        bits.ToString().ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x0000, 0, true, 0x0001)]
    [InlineData(0x0001, 1, true, 0x0003)]
    [InlineData(0x0003, 2, true, 0x0007)]
    [InlineData(0x0007, 3, true, 0x000F)]
    [InlineData(0x000F, 15, true, 0x800F)]
    [InlineData(0x800F, 14, true, 0xC00F)]
    [InlineData(0xC00F, 13, true, 0xE00F)]
    [InlineData(0xE00F, 12, true, 0xF00F)]
    [InlineData(0xF00F, 0, false, 0xF00E)]
    [InlineData(0xF00E, 1, false, 0xF00C)]
    [InlineData(0xF00C, 2, false, 0xF008)]
    [InlineData(0xF008, 3, false, 0xF000)]
    public void SetBits(UInt16 init, int pos, bool value, UInt16 expected)
    {
        Bits16 bits = (new Bits16(init)).SetBit(pos, value);
        bits.Data.ShouldBe(expected);
    }
}
