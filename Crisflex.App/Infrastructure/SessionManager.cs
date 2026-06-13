namespace Crisflex.App.Infrastructure;

/// <summary>
/// Gerencia o estado global da sessão do usuário, conexões e configurações
/// do sistema Crisflex. Centraliza todas as variáveis globais que no VB6
/// eram declaradas em ProjCrisflex.bas e Visdata.bas.
/// </summary>
public static class SessionManager
{
    // ──────────────────────────────────────────────
    // Conexões com banco de dados
    // ──────────────────────────────────────────────
    public static System.Data.IDbConnection? DbSql { get; set; }          // conexão principal (dbSql)
    public static System.Data.IDbConnection? DbUser { get; set; }         // conexão de usuário (dbUser)
    public static System.Data.IDbConnection? DbRelatorio { get; set; }    // conexão de relatório (dbRelatorio)
    public static System.Data.IDbConnection? DbSqlCS { get; set; }        // conexão CrisflexSol (dbSqlCS)
    public static System.Data.IDbConnection? DbTemp { get; set; }         // conexão temporária (dbTemp)

    public const string NomeIni = "ProjCrisflex.INI";

    // Strings de conexão
    public static string Connect { get; set; } = string.Empty;
    public static string ConnectTempDb { get; set; } = string.Empty;
    public static string ConnectCS { get; set; } = string.Empty;

    // ──────────────────────────────────────────────
    // Estado de Conexão
    // ──────────────────────────────────────────────
    public static bool Conectado { get; set; }
    public static bool SqlServer { get; set; } = true;  // sql (True = SQL Server, False = Access)
    public static string BancoAccess { get; set; } = string.Empty;
    public static string StrConnect { get; set; } = string.Empty;

    // ──────────────────────────────────────────────
    // Usuário Logado
    // ──────────────────────────────────────────────
    public static string NomeUsuario { get; set; } = string.Empty;
    public static string Senha { get; set; } = string.Empty;
    public static string HostName { get; set; } = Environment.MachineName;

    // ──────────────────────────────────────────────
    // Empresa / Filial Ativa
    // ──────────────────────────────────────────────
    public static string NomeEmp { get; set; } = string.Empty;
    public static string GsCdEmpresa { get; set; } = string.Empty;       // Código da empresa ativa (char 1)

    // ──────────────────────────────────────────────
    // Configurações do sistema (.INI)
    // ──────────────────────────────────────────────
    public static SisIni Ini { get; set; } = new();

    public class SisIni
    {
        public int Modulo { get; set; }
        public string DiretorioPicture { get; set; } = string.Empty;
        public string DiretorioRelatorio { get; set; } = string.Empty;
        public string DiretorioExe { get; set; } = string.Empty;
        public string DiretorioDefault { get; set; } = string.Empty;
        public string DriveConeccaoDefault { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
        public string DataValidade { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string DatabaseTempDb { get; set; } = string.Empty;
        public string DatabaseRelatorio { get; set; } = string.Empty;
        public string Dsn { get; set; } = string.Empty;
        public string DsnTempDb { get; set; } = string.Empty;
        public string DsnRelatorio { get; set; } = string.Empty;
        public string QueryTimeout { get; set; } = string.Empty;
        public string LoginTimeout { get; set; } = string.Empty;
        public string Servidor { get; set; } = string.Empty;
        public string LoginName { get; set; } = string.Empty;
        public string DrivePadrao { get; set; } = string.Empty;   // 2 chars
        public string ServidorPadrao { get; set; } = string.Empty; // 35 chars
    }

    // ──────────────────────────────────────────────
    // Parâmetros do sistema
    // ──────────────────────────────────────────────
    public static ParametrosSistema Parametro { get; set; } = new();

    public class ParametrosSistema
    {
        public string NomeEmp { get; set; } = string.Empty;
        public int CdEmpresaDef { get; set; }
    }

    // ──────────────────────────────────────────────
    // Prompt List
    // ──────────────────────────────────────────────
    public static PromptListParams Plist { get; set; } = new();

    public class PromptListParams
    {
        public string Tabela { get; set; } = string.Empty;
        public string Cabec { get; set; } = string.Empty;
        public object? FormOrig { get; set; }
        public string[]? Colunas { get; set; }
        public object[]? Objetos { get; set; }
    }

    // ──────────────────────────────────────────────
    // Variáveis diversas (migradas do ProjCrisflex.bas)
    // ──────────────────────────────────────────────
    public static bool Formu { get; set; }
    public static bool Vendas { get; set; }
    public static string TrData { get; set; } = string.Empty;
    public static double ValAdicional { get; set; }
    public static int NrPromptList { get; set; }
    public static string Tabela { get; set; } = string.Empty;
    public static int Selcampo { get; set; }
    public static int Maxitens { get; set; }
    public static int Numpais { get; set; }
    public static int Ncf { get; set; }
    public static bool IndRA { get; set; }
    public static int NcNFFS { get; set; }
    public static string CdFor { get; set; } = string.Empty;
    public static string NFFornecedor { get; set; } = string.Empty;
    public static string NFFor { get; set; } = string.Empty;

    // Variáveis globais de contexto
    public static string GsCdMestre { get; set; } = string.Empty;
    public static string GsCdTpPeca { get; set; } = string.Empty;
    public static string GsSeqFEPV { get; set; } = string.Empty;
    public static string GsCdPedido { get; set; } = string.Empty;
    public static string GsNmRdzParceiro { get; set; } = string.Empty;
    public static string GsTela { get; set; } = string.Empty;
    public static string GsCondPgto { get; set; } = string.Empty;
    public static string GsDtPrazo { get; set; } = string.Empty;
    public static string[] VetorChave { get; set; } = new string[5];
    public static string FlagTpChave { get; set; } = string.Empty;

    // Ficha de fabricação (Apontamento)
    public static FichaInfo Ficha { get; set; } = new();

    public class FichaInfo
    {
        public long NrFicha { get; set; }
        public int SeqOper { get; set; }
        public string UnidOper { get; set; } = string.Empty;
        public DateTime DtChapa { get; set; }
    }
}