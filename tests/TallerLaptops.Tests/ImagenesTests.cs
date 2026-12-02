using System.Text;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Tests;

/// <summary>Solo se aceptan fotos JPEG, PNG o WebP, reconocidas por su contenido.</summary>
public class ImagenesTests
{
    [Fact]
    public void Jpeg_SeReconoce()
    {
        byte[] jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46];
        Assert.Equal("image/jpeg", Imagenes.DetectarTipo(jpeg));
    }

    [Fact]
    public void Png_SeReconoce()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];
        Assert.Equal("image/png", Imagenes.DetectarTipo(png));
    }

    [Fact]
    public void Webp_SeReconoce()
    {
        var webp = Encoding.ASCII.GetBytes("RIFF\0\0\0\0WEBPVP8 ");
        Assert.Equal("image/webp", Imagenes.DetectarTipo(webp));
    }

    [Theory]
    [InlineData("<html><script>alert(1)</script>")] // página web disfrazada de foto
    [InlineData("MZ")]                              // ejecutable de Windows
    [InlineData("")]
    public void OtrosArchivos_SeRechazan(string contenido)
    {
        Assert.Null(Imagenes.DetectarTipo(Encoding.ASCII.GetBytes(contenido)));
    }

    [Fact]
    public void PdfConExtensionJpg_SeRechaza()
    {
        Assert.Null(Imagenes.DetectarTipo(Encoding.ASCII.GetBytes("%PDF-1.7")));
    }
}
