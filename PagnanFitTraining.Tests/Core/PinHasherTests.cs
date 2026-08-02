using PagnanFitTraining.Core.Utils;
using Xunit;

namespace PagnanFitTraining.Tests.Core;

public class PinHasherTests
{
    [Fact]
    public void Hash_RetornaStringNaoVazia()
    {
        var hash = PinHasher.Hash("1234");

        Assert.False(string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void Hash_MesmaEntrada_RetornaMesmoHash()
    {
        var hash1 = PinHasher.Hash("1234");
        var hash2 = PinHasher.Hash("1234");

        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void Hash_EntradasDiferentes_RetornamHashesDiferentes()
    {
        var hash1 = PinHasher.Hash("1234");
        var hash2 = PinHasher.Hash("5678");

        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Hash_NaoRetornaTextoOriginal()
    {
        var pin = "1234";
        var hash = PinHasher.Hash(pin);

        Assert.NotEqual(pin, hash);
    }

    [Fact]
    public void Hash_RetornaBase64Valido()
    {
        var hash = PinHasher.Hash("0000");
        var bytes = Convert.FromBase64String(hash); // lança se não for base64 válido

        Assert.NotEmpty(bytes);
    }

    [Theory]
    [InlineData("0000")]
    [InlineData("9999")]
    [InlineData("1357")]
    [InlineData("")]
    public void Hash_DiversasEntradas_SempreRetornaHash(string pin)
    {
        var hash = PinHasher.Hash(pin);

        Assert.False(string.IsNullOrEmpty(hash));
    }
}
