using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Perfil;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class PerfilService(NutriPlanDbContext dbContext)
{
    public const long MaxFotoPerfilBytes = 5 * 1024 * 1024;

    public Task<PerfilResponse?> ObtenerAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        return dbContext.PerfilesUsuarios
            .AsNoTracking()
            .Where(perfil => perfil.UsuarioId == usuarioId)
            .Select(perfil => new PerfilResponse
            {
                UsuarioId = perfil.UsuarioId,
                Nombre = perfil.Nombre,
                PresupuestoDiario = perfil.PresupuestoDiario,
                OnboardingCompletado = perfil.OnboardingCompletado,
                TieneFotoPerfil = perfil.FotoPerfil != null,
                FotoPerfilActualizadaEnUtc = perfil.FotoPerfilActualizadaEnUtc
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PerfilResponse?> ActualizarAsync(
        string usuarioId,
        ActualizarPerfilRequest request,
        CancellationToken cancellationToken)
    {
        var perfil = await dbContext.PerfilesUsuarios
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return null;
        }

        perfil.Nombre = request.Nombre.Trim();
        perfil.PresupuestoDiario = request.PresupuestoDiario;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new PerfilResponse
        {
            UsuarioId = perfil.UsuarioId,
            Nombre = perfil.Nombre,
            PresupuestoDiario = perfil.PresupuestoDiario,
            OnboardingCompletado = perfil.OnboardingCompletado,
            TieneFotoPerfil = perfil.FotoPerfil != null,
            FotoPerfilActualizadaEnUtc = perfil.FotoPerfilActualizadaEnUtc
        };
    }

    public async Task<PerfilResponse?> CompletarOnboardingAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        var perfil = await dbContext.PerfilesUsuarios
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return null;
        }

        perfil.OnboardingCompletado = true;
        await dbContext.SaveChangesAsync(cancellationToken);

        return CrearRespuesta(perfil);
    }

    public async Task<PerfilFotoResultado?> ObtenerFotoAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        return await dbContext.PerfilesUsuarios
            .AsNoTracking()
            .Where(perfil =>
                perfil.UsuarioId == usuarioId &&
                perfil.FotoPerfil != null &&
                perfil.FotoPerfilTipoContenido != null)
            .Select(perfil => new PerfilFotoResultado
            {
                Contenido = perfil.FotoPerfil!,
                TipoContenido = perfil.FotoPerfilTipoContenido!
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PerfilResponse?> GuardarFotoAsync(
        string usuarioId,
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        var perfil = await dbContext.PerfilesUsuarios
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return null;
        }

        var foto = await LeerYValidarFotoAsync(archivo, cancellationToken);
        perfil.FotoPerfil = foto.Contenido;
        perfil.FotoPerfilTipoContenido = foto.TipoContenido;
        perfil.FotoPerfilActualizadaEnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return CrearRespuesta(perfil);
    }

    public async Task<PerfilResponse?> EliminarFotoAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        var perfil = await dbContext.PerfilesUsuarios
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return null;
        }

        perfil.FotoPerfil = null;
        perfil.FotoPerfilTipoContenido = null;
        perfil.FotoPerfilActualizadaEnUtc = null;

        await dbContext.SaveChangesAsync(cancellationToken);

        return CrearRespuesta(perfil);
    }

    private static PerfilResponse CrearRespuesta(PerfilUsuario perfil)
    {
        return new PerfilResponse
        {
            UsuarioId = perfil.UsuarioId,
            Nombre = perfil.Nombre,
            PresupuestoDiario = perfil.PresupuestoDiario,
            TieneFotoPerfil = perfil.FotoPerfil != null,
            FotoPerfilActualizadaEnUtc = perfil.FotoPerfilActualizadaEnUtc
        };
    }

    private static async Task<PerfilFotoResultado> LeerYValidarFotoAsync(
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        if (archivo.Length <= 0)
        {
            throw new PerfilFotoValidationException(
                "Selecciona una imagen válida.");
        }

        if (archivo.Length > MaxFotoPerfilBytes)
        {
            throw new PerfilFotoValidationException(
                "La imagen no puede superar los 5 MB.");
        }

        await using var entrada = archivo.OpenReadStream();
        await using var salida = new MemoryStream();
        await entrada.CopyToAsync(salida, cancellationToken);

        var contenido = salida.ToArray();
        var tipoContenido = DetectarTipoContenido(contenido);

        if (tipoContenido is null)
        {
            throw new PerfilFotoValidationException(
                "Formato no permitido. Usa JPG, PNG o WebP.");
        }

        if (!string.IsNullOrWhiteSpace(archivo.ContentType) &&
            !EsTipoDeclaradoCompatible(
                archivo.ContentType,
                tipoContenido))
        {
            throw new PerfilFotoValidationException(
                "El formato declarado no coincide con el contenido de la imagen.");
        }

        return new PerfilFotoResultado
        {
            Contenido = contenido,
            TipoContenido = tipoContenido
        };
    }

    private static string? DetectarTipoContenido(byte[] contenido)
    {
        if (contenido.Length >= 3 &&
            contenido[0] == 0xFF &&
            contenido[1] == 0xD8 &&
            contenido[2] == 0xFF)
        {
            return "image/jpeg";
        }

        if (contenido.Length >= 8 &&
            contenido.AsSpan(0, 8).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
        {
            return "image/png";
        }

        if (contenido.Length >= 12 &&
            contenido.AsSpan(0, 4).SequenceEqual(
                [(byte)'R', (byte)'I', (byte)'F', (byte)'F']) &&
            contenido.AsSpan(8, 4).SequenceEqual(
                [(byte)'W', (byte)'E', (byte)'B', (byte)'P']))
        {
            return "image/webp";
        }

        return null;
    }

    private static bool EsTipoDeclaradoCompatible(
        string tipoDeclarado,
        string tipoDetectado)
    {
        var tipoNormalizado = tipoDeclarado.Trim().ToLowerInvariant();

        return tipoNormalizado == tipoDetectado ||
               tipoDetectado == "image/jpeg" && tipoNormalizado == "image/jpg";
    }
}

public sealed class PerfilFotoResultado
{
    public byte[] Contenido { get; init; } = [];

    public string TipoContenido { get; init; } = string.Empty;
}
