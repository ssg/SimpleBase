using NUnit.Framework;
using SimpleBase;
using System;
using System.Text;

namespace SimpleBaseTest.Base32Test;

[TestFixture]
class NanoTest
{
    // test data was generated with a reference implementation using the
    // Nano alphabet "13456789abcdefghijkmnopqrstuwxyz"
    static readonly string[][] testData =
    [
        ["", ""],
        ["f", "er======"],
        ["fo", "esqi===="],
        ["foo", "esqpy==="],
        ["foob", "esqpyri="],
        ["fooba", "esqpyrm3"],
        ["foobar", "esqpyrm3ga======"],
        ["foobar1", "esqpyrm3gari===="],
        ["foobar12", "esqpyrm3garm6==="],
        ["foobar123", "esqpyrm3garm6er="],
        ["foobar1234", "esqpyrm3garm6esn"],
        ["1234567890123456789012345678901234567890", "86s58f3o8rumigbi86s58f3o8rumigbi86s58f3o8rumigbi86s58f3o8rumigbi"],
    ];

    // The last 8 characters of a Nano account address are the 5-byte
    // Blake2b checksum of the public key (byte-reversed) in this alphabet.
    static readonly string[][] addressChecksumData =
    [
        // genesis account
        ["ad15babf01", "nano_3t6k35gi95xu6tergt6p69ck76ogmitsa8mnijtpxm9fkcm736xtoncuohr3"],
        // burn account (all-zero public key)
        ["7c1aa352d6", "nano_1111111111111111111111111111111111111111111111111111hifc8npp"],
    ];

    [Test]
    [TestCaseSource(nameof(testData))]
    public void Encode_ReturnsExpectedValues(string input, string expectedOutput)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(input);
        string result = Base32.Nano.Encode(bytes, padding: true);
        Assert.That(result, Is.EqualTo(expectedOutput));
    }

    [Test]
    [TestCaseSource(nameof(testData))]
    public void Decode_ReturnsExpectedValues(string expectedOutput, string input)
    {
        var bytes = Base32.Nano.Decode(input);
        string result = Encoding.ASCII.GetString(bytes);
        Assert.That(result, Is.EqualTo(expectedOutput));
        bytes = Base32.Nano.Decode(input.ToUpperInvariant());
        result = Encoding.ASCII.GetString(bytes);
        Assert.That(result, Is.EqualTo(expectedOutput));
    }

    [Test]
    [TestCaseSource(nameof(addressChecksumData))]
    public void Encode_AddressChecksum_MatchesAddressSuffix(string checksumHex, string address)
    {
        byte[] checksum = Convert.FromHexString(checksumHex);
        string result = Base32.Nano.Encode(checksum, padding: false);
        Assert.That(result, Is.EqualTo(address[^8..]));
        Assert.That(Base32.Nano.Decode(address[^8..]), Is.EqualTo(checksum));
    }

    [Test]
    public void Encode_NullBytes_ReturnsEmptyString()
    {
        Assert.That(Base32.Nano.Encode(null, true), Is.EqualTo(String.Empty));
    }

    [Test]
    public void Decode_InvalidInput_ThrowsArgumentException()
    {
        // "0", "2", "l" and "v" are not part of the Nano alphabet
        _ = Assert.Throws<ArgumentException>(() => Base32.Nano.Decode("02lv"));
    }
}
