using System.Globalization;
using System.Text;

namespace Crisflex.App.Infrastructure;

/// <summary>
/// Funções utilitárias de manipulação de strings.
/// Migra TrocaChar, Tira_Acento, Tira_Aspa, NumeroPuro, FieldSql,
/// UCase16, PoeBarra, TiraEspaco, PesqTroca, PontoVirg, VirgPonto,
/// TrocaCochChave e demais do Global.bas e ProjCrisflex.bas.
/// </summary>
public static class StringHelpers
{
    /// <summary>
    /// Substitui todas as ocorrências de um caractere por outro.
    /// Equivalente ao TrocaChar() do VB6.
    /// </summary>
    public static string TrocaChar(string texto, string caracOrig, string caracDest)
        => texto.Replace(caracOrig, caracDest);

    /// <summary>
    /// Remove acentos de uma string (substitui caracteres acentuados).
    /// Equivalente ao Tira_Acento() melhorado com Normalization.
    /// </summary>
    public static string RemoveAcentos(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return texto;

        var normalized = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (char c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Substitui aspas simples e duplas por crase (chr(96)).
    /// Equivalente ao Tira_Aspa().
    /// </summary>
    public static string RemoveAspas(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return texto;

        var result = new StringBuilder(texto.Length);
        foreach (char c in texto)
        {
            result.Append(c is '\'' or '\"' ? '`' : c);
        }
        return result.ToString();
    }

    /// <summary>
    /// Remove todos os espaços de uma string.
    /// Equivalente ao TiraEspaco().
    /// </summary>
    public static string RemoveEspacos(string texto)
        => string.IsNullOrEmpty(texto) ? texto : texto.Replace(" ", string.Empty);

    /// <summary>
    /// Extrai apenas os dígitos numéricos de uma string.
    /// Equivalente ao NumeroPuro().
    /// </summary>
    public static string SomenteNumeros(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        var sb = new StringBuilder(texto.Length);
        foreach (char c in texto)
        {
            if (char.IsDigit(c))
                sb.Append(c);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Escapa aspas simples para uso em SQL.
    /// Equivalente ao FieldSql().
    /// </summary>
    public static string EscapeSql(string texto)
        => texto.Replace("'", "''");

    /// <summary>
    /// Converte para maiúsculo (VB6 UCase16 em 32-bit não fazia nada).
    /// Como estamos sempre em 32/64-bit, fazemos o uppercase normalmente.
    /// Equivalente ao UCase16().
    /// </summary>
    public static string UpperCase(string texto)
        => texto.ToUpperInvariant();

    /// <summary>
    /// Remove o terminador null (Chr(0)) de uma string vinda de API Win32.
    /// Equivalente ao PoeBarra().
    /// </summary>
    public static string RemoveNullTerminator(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return texto;

        int nullPos = texto.IndexOf('\0');
        return nullPos >= 0 ? texto[..nullPos] : texto;
    }

    /// <summary>
    /// Substitui ponto por vírgula (formatação BR).
    /// Equivalente ao PontoVirg().
    /// </summary>
    public static string PontoParaVirgula(string texto)
        => texto.Replace(".", ",");

    /// <summary>
    /// Substitui vírgula por ponto (formatação EN/US).
    /// Equivalente ao VirgPonto().
    /// </summary>
    public static string VirgulaParaPonto(string texto)
        => texto.Replace(",", ".");

    /// <summary>
    /// Substitui { } [ ] por ( ) — usado em fórmulas.
    /// Equivalente ao TrocaCochChave().
    /// </summary>
    public static string NormalizarDelimitadores(string texto)
        => texto
            .Replace("{", "(")
            .Replace("}", ")")
            .Replace("[", "(")
            .Replace("]", ")");

    /// <summary>
    /// Substitui todas as ocorrências de string1 por string2.
    /// Equivalente ao PesqTroca().
    /// </summary>
    public static string SubstituirTodas(string texto, string buscar, string substituir)
        => texto.Replace(buscar, substituir);

    /// <summary>
    /// Verifica se um valor está contido em uma lista.
    /// Equivalente ao NaLista().
    /// </summary>
    public static bool EstaNaLista(string? valor, params string?[] lista)
    {
        if (lista is null || lista.Length == 0)
            return false;

        var compara = valor?.Trim().ToUpperInvariant() ?? string.Empty;

        foreach (var item in lista)
        {
            if ((item?.Trim().ToUpperInvariant() ?? string.Empty) == compara)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Verifica se um caractere é um identificador SQL válido.
    /// Equivalente ao Identificador().
    /// </summary>
    public static bool IsSqlIdentifierChar(char c) => c switch
    {
        >= 'A' and <= 'Z' => true,
        >= 'a' and <= 'z' => true,
        >= '0' and <= '9' => true,
        '#' or '$' or '_' => true,
        _ => false
    };

    /// <summary>
    /// Formata CPF: 000.000.000-00
    /// </summary>
    public static string FormatarCpf(string cpf)
    {
        cpf = SomenteNumeros(cpf);
        if (cpf.Length != 11)
            return cpf;

        return Convert.ToUInt64(cpf).ToString(@"000\.000\.000\-00");
    }

    /// <summary>
    /// Formata CNPJ: 00.000.000/0000-00
    /// </summary>
    public static string FormatarCnpj(string cnpj)
    {
        cnpj = SomenteNumeros(cnpj);
        if (cnpj.Length != 14)
            return cnpj;

        return Convert.ToUInt64(cnpj).ToString(@"00\.000\.000\/0000\-00");
    }

    /// <summary>
    /// Preenche uma string à esquerda com zeros até o tamanho desejado.
    /// Usado em CPF/CNPJ. Equivalente a String(11 - Len(...), "0") + valor.
    /// </summary>
    public static string PadLeftZeros(string valor, int tamanho)
        => valor.PadLeft(tamanho, '0');

    /// <summary>
    /// Retorna o conteúdo de um parâmetro entre vírgulas, dado uma posição.
    /// Equivalente ao ProxParm().
    /// </summary>
    public static string ProximoParametro(string texto, int posicao)
    {
        if (string.IsNullOrEmpty(texto) || posicao >= texto.Length)
            return string.Empty;

        int nextComma = texto.IndexOf(',', posicao);
        return nextComma >= 0
            ? texto[posicao..nextComma]
            : texto[posicao..];
    }

    /// <summary>
    /// Verifica se uma string contém parênteses — usado em fórmulas.
    /// Equivalente ao TemParent().
    /// </summary>
    public static bool ContemParenteses(string texto)
        => texto.Contains('(') || texto.Contains(')');

    /// <summary>
    /// Retorna o índice do último parêntese abrindo.
    /// Equivalente ao Ultimo_Abre().
    /// </summary>
    public static int UltimaAberturaParenteses(string texto)
        => texto.LastIndexOf('(');
}