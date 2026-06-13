namespace Crisflex.App.Infrastructure;

/// <summary>
/// Validação de documentos brasileiros (CPF, CNPJ), módulo 11,
/// e criptografia simples. Migra Cpf_Consistir, ValidaCPF, ValidaCNPJ,
/// Modulo11, Cripto e DesCripto do Global.bas.
/// </summary>
public static class DocumentValidators
{
    // Sequências inválidas conhecidas de CPF
    private static readonly HashSet<string> CpfsInvalidos =
    [
        "11111111111", "22222222222", "33333333333", "44444444444",
        "55555555555", "66666666666", "77777777777", "88888888888",
        "99999999999"
    ];

    /// <summary>
    /// Calcula o dígito verificador do módulo 11.
    /// Equivalente ao Modulo11() do VB6.
    /// </summary>
    /// <param name="numero">String contendo o número base (sem DV).</param>
    /// <returns>Dígito verificador como string.</returns>
    public static string Modulo11(string numero)
    {
        if (string.IsNullOrEmpty(numero) || !long.TryParse(numero, out _))
            return string.Empty;

        int produto = 0;
        int multiplicador = 2;

        for (int i = numero.Length - 1; i >= 0; i--)
        {
            produto += (numero[i] - '0') * multiplicador;
            multiplicador = multiplicador == 9 ? 2 : multiplicador + 1;
        }

        int digito = 11 - (produto % 11);
        return (digito > 9 ? 0 : digito).ToString();
    }

    /// <summary>
    /// Valida CNPJ com 14 dígitos.
    /// Equivalente ao ValidaCNPJ() do VB6.
    /// </summary>
    public static bool ValidaCNPJ(string cnpj)
    {
        if (string.IsNullOrEmpty(cnpj))
            return false;

        cnpj = StringHelpers.SomenteNumeros(cnpj);

        if (cnpj.Length != 14)
            return false;

        // Valida primeiro dígito
        if (Modulo11(cnpj[..12]) != cnpj[12..13])
            return false;

        // Valida segundo dígito
        if (Modulo11(cnpj[..13]) != cnpj[13..14])
            return false;

        return true;
    }

    /// <summary>
    /// Valida CPF com 11 dígitos.
    /// Equivalente ao ValidaCPF() do VB6.
    /// </summary>
    public static bool ValidaCPF(string cpf)
    {
        if (string.IsNullOrEmpty(cpf))
            return false;

        cpf = StringHelpers.SomenteNumeros(cpf);

        if (cpf.Length != 11)
            return false;

        // Verifica sequências inválidas
        if (CpfsInvalidos.Contains(cpf))
            return false;

        // Valida primeiro dígito
        int soma = 0;
        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        int resto = soma % 11;
        int digito1 = (resto < 2) ? 0 : 11 - resto;

        if (digito1 != (cpf[9] - '0'))
            return false;

        // Valida segundo dígito
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);

        resto = soma % 11;
        int digito2 = (resto < 2) ? 0 : 11 - resto;

        if (digito2 != (cpf[10] - '0'))
            return false;

        return true;
    }

    /// <summary>
    /// Algoritmo alternativo de validação de CPF (mais próximo do original Cpf_Consistir).
    /// Usa multiplicadores: 10,9,8,7,6,5,4,3,2 para DV1 e 11,10,9,8,7,6,5,4,3,2 para DV2.
    /// Equivalente ao Cpf_Consistir().
    /// </summary>
    public static bool ConsistirCPF(string cpf)
    {
        if (string.IsNullOrEmpty(cpf))
            return false;

        cpf = StringHelpers.SomenteNumeros(cpf);
        cpf = cpf.PadLeft(11, '0');

        if (cpf.Length != 11)
            return false;

        // Cálculo do 1º dígito verificador
        string chave = cpf[..9];
        string mult = "1098765432";
        int total = 0;

        for (int i = 8; i >= 0; i--)
        {
            int digito = chave[i] - '0';
            int fator = i == 0
                ? int.Parse(mult[i..(i + 2)])
                : mult[i + 1] - '0';
            total += digito * fator;
        }

        int dv = 11 - (total % 11);
        if (dv >= 10) dv = 0;

        if (dv != (cpf[9] - '0'))
            return false;

        // Cálculo do 2º dígito verificador
        chave = cpf[..10];
        mult = "111098765432";
        total = 0;

        for (int i = 9; i >= 0; i--)
        {
            int digito = chave[i] - '0';
            int fator = i < 2
                ? int.Parse(mult[(i + 1)..(i + 3)])
                : mult[i + 2] - '0';
            total += digito * fator;
        }

        dv = 11 - (total % 11);
        if (dv >= 10) dv = 0;

        if (dv != (cpf[10] - '0'))
            return false;

        return true;
    }

    // ──────────────────────────────────────────────
    // Criptografia simples (Cripto / DesCripto)
    // ──────────────────────────────────────────────

    // Encoding Windows-1252 (ANSI) usado pelo VB6 Asc()/Chr$()
    private static readonly System.Text.Encoding AnsiEncoding =
        System.Text.Encoding.GetEncoding(1252);

    /// <summary>
    /// Criptografa uma string usando algoritmo proprietário do Crisflex.
    /// Equivalente ao Cripto() do VB6.
    /// Usa encoding Windows-1252 para compatibilidade com Asc()/Chr$() do VB6.
    /// </summary>
    public static string Criptografar(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        // Converte para bytes ANSI (como Asc() faz no VB6)
        byte[] bytes = AnsiEncoding.GetBytes(texto.Trim());
        var result = new System.Text.StringBuilder();
        int anterior = 2;

        foreach (byte b in bytes)
        {
            int k = anterior % 2;
            int x = b;           // byte value = Asc() no VB6
            anterior = x;

            x = x > 127 ? x - 127 - k : x + 127 + k;

            // VB6 Hex$() sem padding: letras maiúsculas, sem zero à esquerda
            result.Append(x.ToString("X"));
        }

        return result.ToString();
    }

    /// <summary>
    /// Descriptografa uma string criptografada pelo Criptografar().
    /// Equivalente ao DesCripto() do VB6.
    /// Usa encoding Windows-1252 para compatibilidade com Chr$() do VB6.
    /// </summary>
    public static string Descriptografar(string hexTexto)
    {
        if (string.IsNullOrEmpty(hexTexto))
            return string.Empty;

        var input = hexTexto.Trim();

        // Divide a string hex em pares de caracteres
        // (como VB6 faz: Step 2 lendo Mid$ de 2 em 2)
        var bytes = new List<byte>();
        int i = 0;
        while (i < input.Length)
        {
            // Lê 1 ou 2 caracteres hex (VB6: Mid$(Letra, i, 2))
            int len = (i + 2 <= input.Length) ? 2 : 1;
            string hexPair = input[i..(i + len)];

            int x = Convert.ToInt32(hexPair, 16);
            bytes.Add((byte)x);
            i += len;
        }

        var byteResult = new List<byte>();
        int anterior = 2;

        foreach (byte b in bytes)
        {
            int k = anterior % 2;
            int x = b;

            x = x > 127 ? x - 127 - k : x + 127 + k;
            anterior = x;

            byteResult.Add((byte)x);
        }

        // Converte bytes ANSI de volta para string (como Chr$() faz no VB6)
        return AnsiEncoding.GetString(byteResult.ToArray());
    }
}