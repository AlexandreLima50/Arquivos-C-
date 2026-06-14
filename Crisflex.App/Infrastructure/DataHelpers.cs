using System.Globalization;
using Microsoft.Data.SqlClient;

namespace Crisflex.App.Infrastructure;

/// <summary>
/// Funções de conversão e tratamento de dados (NULL, datas, números).
/// Migra NullValue, NValue, NValor, TValue, DValue, DNow, NV, NDec,
/// NTC, TC, CVal, TxMskChange, TxMskKeyPress, TxMskLostFocus,
/// DigNumeric, FormMDICentralizar, e demais do Global.bas.
/// </summary>
public static class DataHelpers
{
    // ──────────────────────────────────────────────
    // Tratamento de NULL / Valores padrão
    // ──────────────────────────────────────────────

    /// <summary>
    /// Trata valor nulo com formatação por tipo.
    /// D = Data (dd/MM/yyyy), DT = Data/Hora, H = Hora, T = Texto, N = Numérico.
    /// Equivalente ao NullValue() e NV() do VB6.
    /// </summary>
    public static object NullValue(object? campo, string tipo) => tipo switch
    {
        "D" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy"),
        "DT" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy HH:mm"),
        "H" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("HH:mm"),
        "T" => campo is DBNull or null ? string.Empty : campo.ToString()!.Trim(),
        "N" => campo is DBNull or null ? 0m : Convert.ToDecimal(campo),
        _ => campo is DBNull or null ? string.Empty : campo.ToString()!
    };

    /// <summary>
    /// Versão tipada do NullValue para Data (retorna string formatada).
    /// </summary>
    public static string NullDate(object? campo)
        => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy");

    /// <summary>
    /// Versão tipada do NullValue para Data/Hora.
    /// </summary>
    public static string NullDateTime(object? campo)
        => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy HH:mm");

    /// <summary>
    /// Versão tipada do NullValue para Hora.
    /// </summary>
    public static string NullTime(object? campo)
        => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("HH:mm");

    /// <summary>
    /// Versão tipada do NullValue para Texto (trim e uppercase).
    /// </summary>
    public static string NullText(object? campo)
    {
        if (campo is DBNull or null) return string.Empty;
        return campo.ToString()!.Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Versão tipada do NullValue para Numérico.
    /// </summary>
    public static decimal NullNumeric(object? campo)
        => campo is DBNull or null ? 0m : Convert.ToDecimal(campo);

    /// <summary>
    /// Retorna valor numérico como string (remove formatação de moeda).
    /// Equivalente ao NValue() — Str(Val(IIf(IsNull(...), 0, ...))).
    /// </summary>
    public static string NValue(object? campo)
    {
        var val = campo is DBNull or null ? 0 : Convert.ToDouble(campo);
        return val.ToString("G", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Retorna valor numérico com vírgula convertida para ponto (formato US).
    /// Equivalente ao NValor().
    /// </summary>
    public static string NValor(object? campo)
    {
        var val = campo is DBNull or null ? 0m : Convert.ToDecimal(campo);
        return val.ToString("G", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converte campo para string trimada. Equivalente ao TValue().
    /// </summary>
    public static string TValue(object? campo)
        => campo is DBNull or null ? string.Empty : campo.ToString()!.Trim();

    /// <summary>
    /// Converte campo para DateTime formatado mm/dd/yyyy (formato SQL).
    /// Equivalente ao DValue().
    /// </summary>
    public static string DValue(object? campo)
        => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("MM/dd/yyyy");

    /// <summary>
    /// Converte campo para DateTime formatado dd/MM/yyyy (formato BR).
    /// Equivalente ao DValue1().
    /// </summary>
    public static string DValueBR(object? campo)
        => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy");

    /// <summary>
    /// Retorna a data atual formatada mm/dd/yyyy. Equivalente ao DNow().
    /// </summary>
    public static string DNow() => DateTime.Now.ToString("MM/dd/yyyy");

    /// <summary>
    /// Versão estendida do NV com tratamento de acentos no tipo T.
    /// Equivalente ao NV() completo.
    /// </summary>
    public static object NV(object? campo, string tipo) => tipo switch
    {
        "D" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy"),
        "DT" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("dd/MM/yyyy HH:mm"),
        "H" => campo is DBNull or null ? string.Empty : Convert.ToDateTime(campo).ToString("HH:mm"),
        "T" => StringHelpers.RemoveAcentos(StringHelpers.UpperCase(campo is DBNull or null ? string.Empty : campo.ToString()!.Trim())),
        "N" => campo is DBNull or null ? 0m : Convert.ToDecimal(campo),
        _ => campo is DBNull or null ? string.Empty : campo.ToString()!
    };

    /// <summary>
    /// Formata número com casas decimais e troca vírgula por ponto.
    /// Equivalente ao NDec().
    /// </summary>
    public static string NDec(object? campo, string formato)
    {
        var valor = campo is DBNull or null ? 0m : Convert.ToDecimal(campo);
        return valor.ToString(formato, CultureInfo.InvariantCulture).Replace(",", ".");
    }

    /// <summary>
    /// Converte para string numérica trocando vírgula por ponto.
    /// Equivalente ao NTC().
    /// </summary>
    public static string NTC(object? campo)
    {
        var val = NullValue(campo, "N");
        return val is decimal d ? d.ToString(CultureInfo.InvariantCulture) : val.ToString()!.Replace(",", ".");
    }

    /// <summary>
    /// Troca vírgula por ponto em uma string. Equivalente ao TC().
    /// </summary>
    public static string TC(string campo) => campo.Replace(",", ".");

    /// <summary>
    /// Converte objeto para double, tratando NULL. Equivalente ao CVal().
    /// </summary>
    public static double CVal(object? campo)
    {
        if (campo is DBNull or null) return 0;
        if (campo is string s && string.IsNullOrWhiteSpace(s)) return 0;
        return Convert.ToDouble(campo);
    }

    // ──────────────────────────────────────────────
    // Máscara de Data/Hora (TextBox)
    // ──────────────────────────────────────────────

    /// <summary>
    /// Aplica a máscara de data/hora conforme o MaxLength do TextBox.
    /// Equivalente ao TxMskChange().
    /// </summary>
    public static void AplicarMascaraData(TextBox tx)
    {
        switch (tx.MaxLength)
        {
            case 7: // Mês/Ano: MM/AAAA
                if (tx.SelectionStart == 2 && tx.Text.Length >= 3)
                {
                    tx.Text = tx.Text[..2] + "/" + tx.Text[3..];
                    tx.SelectionStart = 3;
                }
                break;

            case 8: // Data curta: DD/MM/AA
            case 10: // Data: DD/MM/AAAA
                if (tx.SelectionStart == 2 && tx.Text.Length >= 3)
                {
                    tx.Text = tx.Text[..2] + "/" + tx.Text[3..];
                    tx.SelectionStart = 3;
                }
                if (tx.SelectionStart == 5 && tx.Text.Length >= 6)
                {
                    tx.Text = tx.Text[..5] + "/" + tx.Text[6..];
                    tx.SelectionStart = 6;
                }
                break;

            case 14: // Data/Hora: DD/MM/AAAA HH:MM
                if (tx.SelectionStart == 2 && tx.Text.Length >= 3)
                {
                    tx.Text = tx.Text[..2] + "/" + tx.Text[3..];
                    tx.SelectionStart = 3;
                }
                if (tx.SelectionStart == 5 && tx.Text.Length >= 6)
                {
                    tx.Text = tx.Text[..5] + "/" + tx.Text[6..];
                    tx.SelectionStart = 6;
                }
                if (tx.SelectionStart == 8 && tx.Text.Length >= 9)
                {
                    tx.Text = tx.Text[..8] + " " + tx.Text[9..];
                    tx.SelectionStart = 9;
                }
                if (tx.SelectionStart == 11 && tx.Text.Length >= 12)
                {
                    tx.Text = tx.Text[..11] + ":" + tx.Text[12..];
                    tx.SelectionStart = 12;
                }
                break;
        }
    }

    /// <summary>
    /// Valida a digitação de teclas em campos de data.
    /// Retorna o KeyChar processado. Equivalente ao TxMskKeyPress().
    /// </summary>
    public static char ProcessarTeclaData(TextBox tx, char keyChar)
    {
        int sel = tx.SelectionStart;
        int maxLen = tx.MaxLength;

        // Verifica se está sobre uma barra/espaço/dois-pontos
        if (maxLen is 8 or 10)
        {
            if (sel is 2 or 5) { tx.SelectionStart = sel + 1; return '\0'; }
        }
        if (maxLen == 7)
        {
            if (sel == 2) { tx.SelectionStart = sel + 1; return '\0'; }
        }
        if (maxLen == 14)
        {
            if (sel is 2 or 5 or 8 or 11) { tx.SelectionStart = sel + 1; return '\0'; }
        }

        // Backspace sobre separador: retrocede 2 posições
        if (keyChar == '\b' && (sel is 3 or 6 or 9 or 12))
        {
            tx.SelectionStart = sel - 2;
            return '\0';
        }

        // Backspace normal
        if (keyChar == '\b' && sel != 0)
        {
            tx.SelectionStart = sel - 1;
            return '\0';
        }

        // Backspace no início com campo cheio
        if (keyChar == '\b' && tx.Text.Length == maxLen && sel == 0)
            return '\0';

        // Backspace no início com campo incompleto: limpa o campo
        if (keyChar == '\b' && tx.Text.Length != maxLen && sel == 0)
        {
            tx.Text = string.Empty;
            return '\0';
        }

        // Campo cheio e totalmente selecionado: limpa
        if (tx.Text.Length == maxLen && sel == 0 && tx.SelectionLength == tx.Text.Length)
        {
            tx.Text = string.Empty;
            return '\0';
        }

        // Modo insert: sobrepor dados existentes
        int start = sel == 0 ? 1 : sel;
        if (tx.Text.Length != 0 && start <= tx.Text.Length)
        {
            if (tx.Text[start - 1] != ' ')
                tx.SelectionLength = 1;
        }

        // Apenas dígitos
        if (!char.IsDigit(keyChar) && keyChar != '\b')
            return '\0';

        return keyChar;
    }

    /// <summary>
    /// Valida a data ao perder o foco. Equivalente ao TxMskLostFocus().
    /// </summary>
    public static void ValidarMascaraData(TextBox tx)
    {
        if (tx.Text.Length != tx.MaxLength)
        {
            tx.BackColor = Color.FromArgb(255, 0, 0);
            return;
        }

        bool valido = tx.MaxLength switch
        {
            7 => DateTime.TryParseExact("25/" + tx.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out _),
            8 => DateTime.TryParseExact(tx.Text, "dd/MM/yy", null, DateTimeStyles.None, out _),
            10 => DateTime.TryParseExact(tx.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out _),
            14 => DateTime.TryParseExact(tx.Text[..8], "dd/MM/yy", null, DateTimeStyles.None, out _)
                    && TimeOnly.TryParse(tx.Text[9..], out _),
            _ => true
        };

        tx.BackColor = valido ? SystemColors.Window : Color.FromArgb(255, 0, 0);
    }

    /// <summary>
    /// Filtra teclas para campos numéricos.
    /// I = Inteiro, D = Decimal (vírgula é 44), F = Float.
    /// Equivalente ao DigNumeric().
    /// </summary>
    public static char FiltrarTeclaNumerica(char keyChar, string tipo)
    {
        bool isDigit = char.IsDigit(keyChar);
        bool isBackspace = keyChar == '\b';
        bool isComma = keyChar == ',' || keyChar == '.';

        return tipo switch
        {
            "I" => (isDigit || isBackspace) ? keyChar : '\0',
            "D" => (isDigit || isBackspace) ? keyChar : '\0',
            "F" => (isDigit || isBackspace || isComma) ? keyChar : '\0',
            _ => keyChar
        };
    }

    // ──────────────────────────────────────────────
    // Layout e UI
    // ──────────────────────────────────────────────

    /// <summary>
    /// Centraliza um formulário MDI filho na área do MDI Parent.
    /// Equivalente ao FormMDICentralizar().
    /// </summary>
    public static void CentralizarFormMDI(Form formulario, Form mdiParent)
    {
        int width = mdiParent.ClientSize.Width;
        int height = mdiParent.ClientSize.Height;

        formulario.Top = ((height - formulario.Height) / 2) - 50;
        formulario.Left = (width - formulario.Width) / 2;

        if (formulario.Top < 0) formulario.Top = 0;
        if (formulario.Left < 0) formulario.Left = 0;
    }

    /// <summary>
    /// Verifica se um valor é válido como hora (HH:MM).
    /// Equivalente ao IsHour() usado no TxMskLostFocus.
    /// </summary>
    public static bool IsHour(string valor)
        => TimeOnly.TryParse(valor, out _);

    /// <summary>
    /// Verifica se um valor é uma data válida.
    /// </summary>
    public static bool IsDate(string valor)
        => DateTime.TryParse(valor, out _);

    /// <summary>
    /// Verifica se um valor é numérico.
    /// </summary>
    public static bool IsNumeric(string valor)
        => decimal.TryParse(valor, out _);

    public static bool TryParseDecimal(string? valor, out decimal resultado)
    {
        resultado = 0m;
        if (string.IsNullOrWhiteSpace(valor)) return false;

        var texto = valor.Trim();
        return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out resultado)
            || decimal.TryParse(texto.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out resultado);
    }

    public static decimal ToDecimalOrZero(string? valor)
        => TryParseDecimal(valor, out var resultado) ? resultado : 0m;

    public static decimal? ToNullableDecimal(string? valor)
        => TryParseDecimal(valor, out var resultado) ? resultado : null;

    public static bool TryParseDouble(string? valor, out double resultado)
    {
        resultado = 0d;
        if (string.IsNullOrWhiteSpace(valor)) return false;

        var texto = valor.Trim();
        return double.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out resultado)
            || double.TryParse(texto.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out resultado);
    }

    public static double? ToNullableDouble(string? valor)
        => TryParseDouble(valor, out var resultado) ? resultado : null;

    /// <summary>
    /// Retorna a data de hoje no formato dd/MM/yyyy.
    /// </summary>
    public static string HojeBR() => DateTime.Now.ToString("dd/MM/yyyy");

    /// <summary>
    /// Retorna a hora atual no formato HH:mm.
    /// </summary>
    public static string HoraAtual() => DateTime.Now.ToString("HH:mm");

    /// <summary>
    /// Formata um valor DateTime como dd/MM/yyyy.
    /// </summary>
    public static string FormatDate(DateTime? date)
        => date?.ToString("dd/MM/yyyy") ?? string.Empty;

    /// <summary>
    /// Formata um valor DateTime como dd/MM/yyyy HH:mm.
    /// </summary>
    public static string FormatDateTime(DateTime? date)
        => date?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;
}
