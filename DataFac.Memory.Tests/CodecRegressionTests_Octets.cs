using Shouldly;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace DataFac.Memory.Tests;

public class CodecRegressionTests_Octets
{
    [Theory]
    [InlineData(null, 0, "")]
    [InlineData("", 1, "01")]
    [InlineData(null, 4, "00-00-00-00")]
    [InlineData("", 4, "01-00-00-00")]
    [InlineData("0", 4, "02-30-00-00")]
    [InlineData("01", 4, "03-30-31-00")]
    [InlineData("012", 4, "04-30-31-32")]
    public void Roundtrip_Octets_Small(in string? input, int bufferSize, string expectedBytes)
    {
        Octets? value = input switch
        {
            null => null,
            "" => Octets.Empty,
            _ => new Octets(Encoding.UTF8.GetBytes(input))
        };
        Span<byte> buffer = stackalloc byte[bufferSize];
        Codec_Octets_NE.WriteToSpan(buffer, value);
        string.Join("-", buffer.ToArray().Select(b => b.ToString("X2"))).ShouldBe(expectedBytes);
        Octets? copy = Codec_Octets_NE.ReadFromSpan(buffer);
        copy.ShouldBe(value);
    }

    [Theory]
    [InlineData(-1, 256)]
    [InlineData(0, 256)]
    [InlineData(1, 256)]
    [InlineData(254, 256)]
    public void Roundtrip_Octets_Large(int valueLength, int bufferSize)
    {
        Octets? value = valueLength switch
        {
            -1 => null,
            0 => Octets.Empty,
            _ => new Octets(Encoding.UTF8.GetBytes(new string('A', valueLength)))
        };
        Span<byte> buffer = stackalloc byte[bufferSize];
        Codec_Octets_NE.WriteToSpan(buffer, value);
        Octets? copy = Codec_Octets_NE.ReadFromSpan(buffer);
        copy.ShouldBe(value);
    }

    [Theory]
    [InlineData(255, 256)]
    public void Roundtrip_Octets_Fails_EncodedValueTooLarge(int valueLength, int bufferSize)
    {
        Octets? value = valueLength switch
        {
            -1 => null,
            0 => Octets.Empty,
            _ => new Octets(Encoding.UTF8.GetBytes(new string('A', valueLength)))
        };
        Span<byte> buffer = stackalloc byte[bufferSize];
        ArgumentException? ex = null;
        try
        {
            Codec_Octets_NE.WriteToSpan(buffer, value);
        }
        catch (ArgumentException e)
        {
            ex = e;
        }
        ex.ShouldNotBeNull();
        ex.Message.ShouldStartWith("Destination is too short.");
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(16, 16)]
    [InlineData(128, 128)]
    public void Roundtrip_Octets_Fails_OutputBufferTooSmall(int valueLength, int bufferSize)
    {
        Octets? value = valueLength switch
        {
            -1 => null,
            0 => Octets.Empty,
            _ => new Octets(Encoding.UTF8.GetBytes(new string('A', valueLength)))
        };
        Span<byte> buffer = stackalloc byte[bufferSize];
        ArgumentException? ex = null;
        try
        {
            Codec_Octets_NE.WriteToSpan(buffer, value);
        }
        catch (ArgumentException e)
        {
            ex = e;
        }
        ex.ShouldNotBeNull();
        ex.Message.ShouldStartWith("Destination is too short.");
    }

    [Theory]
    [InlineData("0123", 257)]
    public void Roundtrip_Octets_Fails_OutputBufferTooLarge(in string? input, int bufferSize)
    {
        Octets? value = input switch
        {
            null => null,
            "" => Octets.Empty,
            _ => new Octets(Encoding.UTF8.GetBytes(input))
        };
        Span<byte> buffer = stackalloc byte[bufferSize];
        ArgumentException? ex = null;
        try
        {
            Codec_Octets_NE.WriteToSpan(buffer, value);
        }
        catch (ArgumentException e)
        {
            ex = e;
        }
        ex.ShouldNotBeNull();
        ex.Message.ShouldStartWith("Length must be <= 256 bytes.");
    }
}
