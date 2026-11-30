using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NutriPlan.Api.Auth;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Auth;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class AuthService(
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager,
    NutriPlanDbContext dbContext,
    IOptions<JwtOptions> jwtOptions)
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<IdentityResult> RegistrarAsync(
        RegistroUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var email = request.Email.Trim();
        var usuarioExistente = await userManager.FindByEmailAsync(email);

        if (usuarioExistente is not null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateEmail",
                Description = "El correo electrónico ya está registrado."
            });
        }

        var usuario = new Usuario
        {
            UserName = email,
            Email = email
        };

        var resultado = await userManager.CreateAsync(usuario, request.Password);

        if (!resultado.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            return resultado;
        }

        dbContext.PerfilesUsuarios.Add(new PerfilUsuario
        {
            UsuarioId = usuario.Id,
            Nombre = request.Nombre.Trim()
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return IdentityResult.Success;
    }

    public async Task<InicioSesionResponse?> IniciarSesionAsync(
        InicioSesionRequest request,
        CancellationToken cancellationToken)
    {
        var usuario = await userManager.FindByEmailAsync(request.Email.Trim());

        if (usuario is null)
        {
            return null;
        }

        var resultado = await signInManager.CheckPasswordSignInAsync(
            usuario,
            request.Password,
            lockoutOnFailure: true);

        if (!resultado.Succeeded || usuario.Email is null)
        {
            return null;
        }

        return CrearRespuestaSesion(usuario);
    }

    public async Task<GoogleLoginResult> IniciarSesionConGoogleAsync(
        string providerKey,
        string email,
        string? nombre,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            cancellationToken);

        var usuario = await userManager.FindByLoginAsync(
            GoogleAuthenticationOptions.ProviderName,
            providerKey);
        var esNuevoUsuario = false;

        if (usuario is null)
        {
            usuario = await userManager.FindByEmailAsync(email.Trim());
        }

        if (usuario is null)
        {
            usuario = new Usuario
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                EmailConfirmed = true
            };
            esNuevoUsuario = true;

            var resultadoCreacion = await userManager.CreateAsync(usuario);

            if (!resultadoCreacion.Succeeded)
            {
                return new GoogleLoginResult(
                    null,
                    "No pudimos crear tu cuenta de NutriPlan.");
            }

            dbContext.PerfilesUsuarios.Add(new PerfilUsuario
            {
                UsuarioId = usuario.Id,
                Nombre = string.IsNullOrWhiteSpace(nombre)
                    ? email.Split('@')[0]
                    : nombre.Trim()
            });
        }

        var logins = await userManager.GetLoginsAsync(usuario);
        var googleLogin = logins.FirstOrDefault(login =>
            login.LoginProvider == GoogleAuthenticationOptions.ProviderName);

        if (googleLogin is null)
        {
            var resultadoVinculacion = await userManager.AddLoginAsync(
                usuario,
                new UserLoginInfo(
                    GoogleAuthenticationOptions.ProviderName,
                    providerKey,
                    "Google"));

            if (!resultadoVinculacion.Succeeded)
            {
                return new GoogleLoginResult(
                    null,
                    "No pudimos vincular tu cuenta de Google con NutriPlan.");
            }
        }

        if (esNuevoUsuario)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return new GoogleLoginResult(CrearRespuestaSesion(usuario), null);
    }

    private InicioSesionResponse CrearRespuestaSesion(Usuario usuario)
    {
        var ahora = DateTime.UtcNow;
        var expiraEn = ahora.AddMinutes(_jwtOptions.ExpirationMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
            new Claim(ClaimTypes.Email, usuario.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: ahora,
            expires: expiraEn,
            signingCredentials: credentials);

        return new InicioSesionResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEnUtc = expiraEn,
            Usuario = new UsuarioResponse
            {
                Id = usuario.Id,
                Email = usuario.Email ?? string.Empty
            }
        };
    }

    public async Task<IdentityResult> CambiarContrasenaAsync(
        string usuarioId,
        CambiarContrasenaRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.NuevaContrasena != request.ConfirmacionNuevaContrasena)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordConfirmationMismatch",
                Description = "Las contraseñas nuevas no coinciden."
            });
        }

        var usuario = await userManager.FindByIdAsync(usuarioId);

        if (usuario is null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "UserNotFound",
                Description = "No encontramos el usuario autenticado."
            });
        }

        var resultado = await userManager.ChangePasswordAsync(
            usuario,
            request.ContrasenaActual,
            request.NuevaContrasena);

        if (resultado.Succeeded)
        {
            return resultado;
        }

        return IdentityResult.Failed(
            resultado.Errors.Select(error => new IdentityError
            {
                Code = error.Code,
                Description = DescribirErrorContrasena(error)
            }).ToArray());
    }

    private static string DescribirErrorContrasena(IdentityError error)
    {
        return error.Code switch
        {
            "PasswordMismatch" => "La contraseña actual no es correcta.",
            "PasswordTooShort" => "La nueva contraseña debe tener al menos 8 caracteres.",
            "PasswordRequiresDigit" =>
                "La nueva contraseña debe incluir al menos un número.",
            "PasswordRequiresLower" =>
                "La nueva contraseña debe incluir al menos una letra minúscula.",
            "PasswordRequiresUpper" =>
                "La nueva contraseña debe incluir al menos una letra mayúscula.",
            "PasswordRequiresNonAlphanumeric" =>
                "La nueva contraseña debe incluir un símbolo.",
            _ => error.Description
        };
    }
}

public sealed record GoogleLoginResult(
    InicioSesionResponse? Respuesta,
    string? Mensaje);
