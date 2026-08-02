using System.Data;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data;

public static class EsquemaExtras
{
    public static async Task GarantirColunasAsync(AppDbContext db)
    {
        // v2 - exercício pessoal
        await GarantirColunaAsync(db, "Exercicios", "EhPersonalizado", "INTEGER NOT NULL DEFAULT 0");
        await GarantirColunaAsync(db, "Exercicios", "UsuarioId", "INTEGER NULL");
    }

    private static async Task GarantirColunaAsync(AppDbContext db, string tabela, string coluna, string definicaoSql)
    {
        if (!await TabelaExisteAsync(db, tabela))
            return;

        if (await ColunaExisteAsync(db, tabela, coluna))
            return;

        await db.Database.ExecuteSqlRawAsync(
            $"ALTER TABLE \"{tabela}\" ADD COLUMN \"{coluna}\" {definicaoSql};");
    }

    public static async Task<bool> TabelaExisteAsync(AppDbContext db, string tabela)
    {
        var conexao = db.Database.GetDbConnection();
        var jaEstavaAberta = conexao.State == ConnectionState.Open;

        if (!jaEstavaAberta)
            await conexao.OpenAsync();

        try
        {
            using var comando = conexao.CreateCommand();
            comando.CommandText =
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $nome;";

            var parametro = comando.CreateParameter();
            parametro.ParameterName = "$nome";
            parametro.Value = tabela;
            comando.Parameters.Add(parametro);

            var total = Convert.ToInt64(await comando.ExecuteScalarAsync());
            return total > 0;
        }
        finally
        {
            if (!jaEstavaAberta)
                await conexao.CloseAsync();
        }
    }

    private static async Task<bool> ColunaExisteAsync(AppDbContext db, string tabela, string coluna)
    {
        var conexao = db.Database.GetDbConnection();
        var jaEstavaAberta = conexao.State == ConnectionState.Open;

        if (!jaEstavaAberta)
            await conexao.OpenAsync();

        try
        {
            using var comando = conexao.CreateCommand();
            comando.CommandText = $"PRAGMA table_info(\"{tabela}\");";

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (string.Equals(reader.GetString(1), coluna, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
        finally
        {
            if (!jaEstavaAberta)
                await conexao.CloseAsync();
        }
    }
}
