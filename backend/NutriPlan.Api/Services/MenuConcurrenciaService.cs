using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NutriPlan.Api.Data;

namespace NutriPlan.Api.Services;

public sealed class MenuConcurrenciaService(NutriPlanDbContext dbContext)
{
    public async Task BloquearUsuarioAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        var transaction = dbContext.Database.CurrentTransaction
            ?? throw new InvalidOperationException(
                "El bloqueo de menú requiere una transacción activa.");

        var connection = dbContext.Database.GetDbConnection();
        await using var command = connection.CreateCommand();

        command.Transaction = transaction.GetDbTransaction();
        command.CommandText =
            "SELECT `Id` FROM `AspNetUsers` WHERE `Id` = @usuarioId FOR UPDATE;";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@usuarioId";
        parameter.Value = usuarioId;
        command.Parameters.Add(parameter);

        var resultado = await command.ExecuteScalarAsync(cancellationToken);

        if (resultado is null)
        {
            throw new KeyNotFoundException("El usuario autenticado no existe.");
        }
    }
}
