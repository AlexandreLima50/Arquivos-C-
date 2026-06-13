using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Crisflex.App.Infrastructure;

/// <summary>
/// Helper centralizado para conexões e operações com banco de dados.
/// Migra as funções DBO(), DbOpen(), DbClose(), DbOpenCS(), CriarProcSql(),
/// EliminarProcSql() e utilitários do ProjCrisflex.bas.
/// </summary>
public static class DatabaseHelper
{
    private static string? _connectionString;

    /// <summary>
    /// Retorna a connection string configurada via appsettings.json,
    /// garantindo que Encrypt=False e TrustServerCertificate=True
    /// estejam sempre presentes (exigidos para SQL Server em rede interna sem SSL).
    /// </summary>
    public static string GetConnectionString()
    {
        if (_connectionString is not null)
            return _connectionString;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var rawConnStr = config.GetConnectionString("CrisflexDb")
            ?? throw new InvalidOperationException("ConnectionString 'CrisflexDb' não encontrada no appsettings.json.");

        // Garante que os parâmetros de criptografia estejam sempre corretos
        // para ambientes de rede interna sem certificados SSL.
        var builder = new SqlConnectionStringBuilder(rawConnStr)
        {
            Encrypt = false,
            TrustServerCertificate = true
        };

        _connectionString = builder.ConnectionString;
        return _connectionString;
    }

    /// <summary>
    /// Cria e abre uma nova conexão SQL Server. Equivalente ao DbOpen() do VB6.
    /// </summary>
    public static SqlConnection OpenConnection()
    {
        var connStr = GetConnectionString();
        var connection = new SqlConnection(connStr);
        connection.Open();
        SessionManager.Conectado = true;
        return connection;
    }

    /// <summary>
    /// Abre a conexão principal e armazena no SessionManager.
    /// Equivalente ao DBO() do ProjCrisflex.bas.
    /// </summary>
    public static async Task<bool> DbOpenAsync()
    {
        if (SessionManager.Conectado)
            return true;

        try
        {
            var connection = OpenConnection();
            SessionManager.DbSql = connection;
            SessionManager.Conectado = true;
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro de conexão: {ex.Message}");
            SessionManager.Conectado = false;
            return false;
        }
    }

    /// <summary>
    /// Versão síncrona do DbOpen.
    /// </summary>
    public static bool DbOpen()
    {
        if (SessionManager.Conectado)
            return true;

        try
        {
            var connection = OpenConnection();
            SessionManager.DbSql = connection;
            SessionManager.Conectado = true;
            return true;
        }
        catch
        {
            SessionManager.Conectado = false;
            return false;
        }
    }

    /// <summary>
    /// Fecha a conexão principal. Equivalente ao DbClose() do VB6.
    /// </summary>
    public static bool DbClose()
    {
        try
        {
            SessionManager.DbSql?.Close();
            SessionManager.DbSql?.Dispose();
            SessionManager.DbSql = null;
            SessionManager.Conectado = false;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Abre conexão com o banco CrisflexSol. Equivalente ao DbOpenCS().
    /// </summary>
    public static bool DbOpenCS()
    {
        try
        {
            var cs = GetConnectionString().Replace("Crisflex", "CrisflexSol");
            var connection = new SqlConnection(cs);
            connection.Open();
            SessionManager.DbSqlCS = connection;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Executa um comando SQL sem retorno (INSERT, UPDATE, DELETE).
    /// </summary>
    public static int Execute(string sql)
    {
        using var conn = OpenConnection();
        return conn.Execute(sql);
    }

    /// <summary>
    /// Executa um comando SQL sem retorno usando a conexão ativa.
    /// </summary>
    public static int ExecuteOnActive(string sql)
    {
        if (SessionManager.DbSql is not SqlConnection conn || conn.State != System.Data.ConnectionState.Open)
        {
            using var newConn = OpenConnection();
            return newConn.Execute(sql);
        }
        return conn.Execute(sql);
    }

    /// <summary>
    /// Executa uma query e retorna uma lista de objetos tipados.
    /// </summary>
    public static IEnumerable<T> Query<T>(string sql)
    {
        using var conn = OpenConnection();
        return conn.Query<T>(sql);
    }

    /// <summary>
    /// Garante que o recordset seja completamente percorrido para
    /// obter RecordCount correto. Equivalente a connection_is_busy().
    /// </summary>
    public static List<T> FetchAll<T>(string sql)
    {
        using var conn = OpenConnection();
        return conn.Query<T>(sql).AsList();
    }

    /// <summary>
    /// Escapa aspas simples para SQL. Equivalente ao FieldSql().
    /// </summary>
    public static string EscapeSql(string field)
        => field.Replace("'", "''");

    /// <summary>
    /// Converte um array de bytes timestamp para string hexadecimal.
    /// Equivalente ao timestamp() do VB6.
    /// </summary>
    public static string Timestamp(byte[] ts)
    {
        if (ts is null || ts.Length != 8)
            return "0x0000000000000000";

        return "0x" + Convert.ToHexString(ts);
    }

    /// <summary>
    /// Retorna a próxima sequência de uma tabela, útil para
    /// evitar conflitos de PK. Adaptado de GerarOcorrenciaGenerica.
    /// </summary>
    public static int GetNextSequence<T>(
        string tableName, string pkColumn, string? whereClause = null)
    {
        var sql = $"SELECT COALESCE(MAX({pkColumn}), 0) + 1 FROM {tableName}";
        if (!string.IsNullOrWhiteSpace(whereClause))
            sql += $" WHERE {whereClause}";

        using var conn = OpenConnection();
        return conn.ExecuteScalar<int>(sql);
    }

    /// <summary>
    /// Verifica se uma stored procedure temporária existe no tempdb
    /// antes de recriá-la. Adaptado de CriarProcSql.
    /// </summary>
    public static bool TempProcExists(string procName)
    {
        var fullName = $"##{procName}{SessionManager.HostName}";
        using var conn = OpenConnection();
        var count = conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM tempdb..sysobjects WHERE name = @name",
            new { name = fullName });
        return count > 0;
    }

    /// <summary>
    /// Dropa uma stored procedure temporária. Equivalente ao EliminarProcSql().
    /// </summary>
    public static void DropTempProc(string procName)
    {
        var fullName = $"##{procName}{SessionManager.HostName}";
        using var conn = OpenConnection();
        conn.Execute(
            $"IF EXISTS (SELECT name FROM tempdb..sysobjects WHERE name = @name) DROP PROC [{fullName}]",
            new { name = fullName });
    }
}