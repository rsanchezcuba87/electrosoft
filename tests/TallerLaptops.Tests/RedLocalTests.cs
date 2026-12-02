using System.Net;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Tests;

/// <summary>La cuenta inicial del dueño solo se puede crear desde la computadora del taller.</summary>
public class RedLocalTests
{
    private static readonly IPAddress IpServidor = IPAddress.Parse("192.168.1.10");

    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("::ffff:127.0.0.1")]
    public void Localhost_EsLocal(string remota)
    {
        Assert.True(RedLocal.EsLocal(IPAddress.Parse(remota), IpServidor));
    }

    [Fact]
    public void MismaIpQueElServidor_EsLocal()
    {
        Assert.True(RedLocal.EsLocal(IPAddress.Parse("192.168.1.10"), IpServidor));
    }

    [Fact]
    public void MismaIp_EnFormatoIPv6Mapeado_EsLocal()
    {
        Assert.True(RedLocal.EsLocal(IPAddress.Parse("::ffff:192.168.1.10"), IpServidor));
    }

    [Theory]
    [InlineData("192.168.1.25")]
    [InlineData("::ffff:192.168.1.25")]
    [InlineData("10.0.0.5")]
    [InlineData("8.8.8.8")]
    public void OtraComputadora_NoEsLocal(string remota)
    {
        Assert.False(RedLocal.EsLocal(IPAddress.Parse(remota), IpServidor));
    }

    [Fact]
    public void SinIpLocalConocida_OtraComputadora_NoEsLocal()
    {
        Assert.False(RedLocal.EsLocal(IPAddress.Parse("192.168.1.25"), null));
    }
}
