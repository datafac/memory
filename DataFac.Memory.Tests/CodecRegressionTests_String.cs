using Shouldly;
using System;
using System.Linq;
using Xunit;

namespace DataFac.Memory.Tests
{
    public class CodecRegressionTests_String
    {
        [Theory]
        [InlineData(null, 0, "")]
        [InlineData("", 1, "01")]
        [InlineData(null, 4, "00-00-00-00")]
        [InlineData("", 4, "01-00-00-00")]
        [InlineData("0", 4, "02-30-00-00")]
        [InlineData("01", 4, "03-30-31-00")]
        [InlineData("012", 4, "04-30-31-32")]
        public void Roundtrip_String_Small(in String? value, int bufferSize, string expectedBytes)
        {
            Span<byte> buffer = stackalloc byte[bufferSize];
            Codec_String_NE.WriteToSpan(buffer, value);
            string.Join("-", buffer.ToArray().Select(b => b.ToString("X2"))).ShouldBe(expectedBytes);
            String? copy = Codec_String_NE.ReadFromSpan(buffer);
            copy.ShouldBe(value);
        }

        [Theory]
        [InlineData(-1, 256)]
        [InlineData(0, 256)]
        [InlineData(1, 256)]
        [InlineData(254, 256)]
        public void Roundtrip_String_Large(int valueLength, int bufferSize)
        {
            string? value = valueLength switch
            {
                -1 => null,
                0 => string.Empty,
                _ => new string('A', valueLength)
            };
            Span<byte> buffer = stackalloc byte[bufferSize];
            Codec_String_NE.WriteToSpan(buffer, value);
            String? copy = Codec_String_NE.ReadFromSpan(buffer);
            copy.ShouldBe(value);
        }

        [Theory]
        [InlineData(255, 256)]
        public void Roundtrip_String_Fails_EncodedValueTooLarge(int valueLength, int bufferSize)
        {
            string? value = valueLength switch
            {
                -1 => null,
                0 => string.Empty,
                _ => new string('A', valueLength)
            };
            Span<byte> buffer = stackalloc byte[bufferSize];
            ArgumentException? ex = null;
            try
            {
                Codec_String_NE.WriteToSpan(buffer, value);
            }
            catch (ArgumentException e)
            {
                ex = e;
            }
            ex.ShouldNotBeNull();
#if NET5_0_OR_GREATER
            ex.Message.ShouldStartWith("The output byte buffer is too small to contain the encoded data");
#else
            ex.Message.ShouldStartWith("Encoded value must be <= 254 bytes.");
#endif
        }

        [Theory]
        [InlineData(4, 4)]
        [InlineData(16, 16)]
        [InlineData(128, 128)]
        public void Roundtrip_String_Fails_OutputBufferTooSmall(int valueLength, int bufferSize)
        {
            string? value = valueLength switch
            {
                -1 => null,
                0 => string.Empty,
                _ => new string('A', valueLength)
            };
            Span<byte> buffer = stackalloc byte[bufferSize];
            ArgumentException? ex = null;
            try
            {
                Codec_String_NE.WriteToSpan(buffer, value);
            }
            catch (ArgumentException e)
            {
                ex = e;
            }
            ex.ShouldNotBeNull();
#if NET5_0_OR_GREATER
            ex.Message.ShouldStartWith("The output byte buffer is too small to contain the encoded data");
#else
            // net481
            ex.Message.ShouldBe("Destination is too short.");
#endif
        }

        [Theory]
        [InlineData("0123", 257)]
        public void Roundtrip_String_Fails_OutputBufferTooLarge(in String? value, int bufferSize)
        {
            Span<byte> buffer = stackalloc byte[bufferSize];
            ArgumentException? ex = null;
            try
            {
                Codec_String_NE.WriteToSpan(buffer, value);
            }
            catch (ArgumentException e)
            {
                ex = e;
            }
            ex.ShouldNotBeNull();
            ex.Message.ShouldStartWith("Length must be <= 256 bytes.");
        }
    }
}
