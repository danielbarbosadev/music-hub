using Microsoft.EntityFrameworkCore;

namespace music_hub.Controllers;

internal static class FotoUpload
{
    private const int TamanhoMaximo = 2 * 1024 * 1024;

    private static readonly Dictionary<string, string> TiposPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp"
    };

    public static string? Validar(IFormFile? foto, bool obrigatoria = false)
    {
        if (foto == null)
            return obrigatoria ? "Selecione uma imagem." : null;

        if (foto.Length == 0)
            return "O arquivo de imagem está vazio.";

        if (foto.Length > TamanhoMaximo)
            return "A imagem deve ter no máximo 2 MB.";

        var extensao = Path.GetExtension(foto.FileName);
        if (!TiposPermitidos.TryGetValue(extensao, out var tipoMime) ||
            !string.Equals(foto.ContentType, tipoMime, StringComparison.OrdinalIgnoreCase))
        {
            return "Selecione uma imagem JPG, JPEG, PNG ou WEBP.";
        }

        return null;
    }

    public static async Task<string> SalvarAsync(IFormFile foto, IWebHostEnvironment environment, string pasta)
    {
        var diretorio = Path.Combine(environment.WebRootPath, "imgs", pasta);
        Directory.CreateDirectory(diretorio);

        var extensao = Path.GetExtension(foto.FileName).ToLowerInvariant();
        var nomeArquivo = $"{Guid.NewGuid():N}{extensao}";
        var caminhoArquivo = Path.Combine(diretorio, nomeArquivo);
        var stream = new FileStream(caminhoArquivo, FileMode.CreateNew);

        try
        {
            await using (stream)
            {
                await foto.CopyToAsync(stream);
            }
        }
        catch
        {
            File.Delete(caminhoArquivo);
            throw;
        }

        return $"/imgs/{pasta}/{nomeArquivo}";
    }

    public static async Task SalvarCadastroAsync(
        DbContext context, IFormFile? foto, IWebHostEnvironment environment,
        string pasta, Action<string?> definirCaminho)
    {
        var caminho = foto == null ? null : await SalvarAsync(foto, environment, pasta);
        definirCaminho(caminho);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (caminho != null)
            {
                File.Delete(Path.Combine(environment.WebRootPath, "imgs", pasta, Path.GetFileName(caminho)));
            }

            throw;
        }
    }
}
