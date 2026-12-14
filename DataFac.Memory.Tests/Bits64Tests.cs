using Shouldly;
using System;
using Xunit;

namespace DataFac.Memory.Tests;

public class Bits64Tests
{
    [Theory]
    [InlineData(default(UInt64), "0x0000000000000000")]
    [InlineData(1, "0x0000000000000001")]
    [InlineData(UInt64.MaxValue, "0xFFFFFFFFFFFFFFFF")]
    public void InitBits(UInt64 data, string expected)
    {
        Bits64 bits = new Bits64(data);
        bits.ToString().ShouldBe(expected);
    }

    [Theory]
    [InlineData(0x0000000000000000, 0, true, 0x0000000000000001)]
    [InlineData(0x0000000000000001, 1, true, 0x0000000000000003)]
    [InlineData(0x0000000000000003, 2, true, 0x0000000000000007)]
    [InlineData(0x0000000000000007, 3, true, 0x000000000000000F)]
    [InlineData(0x000000000000000F, 63, true, 0x800000000000000F)]
    [InlineData(0x800000000000000F, 62, true, 0xC00000000000000F)]
    [InlineData(0xC00000000000000F, 61, true, 0xE00000000000000F)]
    [InlineData(0xE00000000000000F, 60, true, 0xF00000000000000F)]
    [InlineData(0xF00000000000000F, 0, false, 0xF00000000000000E)]
    [InlineData(0xF00000000000000E, 1, false, 0xF00000000000000C)]
    [InlineData(0xF00000000000000C, 2, false, 0xF000000000000008)]
    [InlineData(0xF000000000000008, 3, false, 0xF000000000000000)]
    public void SetBits(UInt64 init, int pos, bool value, UInt64 expected)
    {
        Bits64 bits = (new Bits64(init)).SetBit(pos, value);
        bits.Data.ShouldBe(expected);
    }
}