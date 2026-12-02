namespace TallerLaptops.Web.Services.Seguridad;

/// <summary>Validación de fotos subidas: se mira el contenido real del archivo, no su nombre ni su extensión.</summary>
public static class Imagenes
{
    public const long TamanoMaximo = 8 * 1024 * 1024; // 8 MB por foto

    /// <summary>Devuelve el tipo MIME si los primeros bytes son de un JPEG, PNG o WebP; si no, null.</summary>
    public static string? DetectarTipo(ReadOnlySpan<byte> datos)
    {
        if (datos.Length >= 3 && datos[0] == 0xFF && datos[1] == 0xD8 && datos[2] == 0xFF)
            return "image/jpeg";

        if (datos.Length >= 8 && datos[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            return "image/png";

        if (datos.Length >= 12 &&
            datos[..4].SequenceEqual("RIFF"u8) &&
            datos[8..12].SequenceEqual("WEBP"u8))
            return "image/webp";

        return null;
    }
}
