namespace Crisflex.App.Infrastructure;

/// <summary>
/// Funções de validação de campos e formulários.
/// Migra Checa_Data, Checa_Indicador, Checa_Numerico, Limpa_Tela,
/// Procura_Vermelho, Verifica_Tela e utilitários do Global.bas.
/// </summary>
public static class ValidationHelpers
{
    private static readonly Color ErrorColor = Color.FromArgb(255, 0, 0);
    private static readonly Color NormalColor = SystemColors.Window;

    public const string NotInformation = "Campo Não Informado !!!";
    public const string NotFound1 = " Não Cadastrado !!!";
    public const string NotFound2 = " Não Cadastrada !!!";
    public const string NotDate = "Data Inválida !!!";
    public const string CorrectRedFields = "Corrija Campos em Vermelho !!!";

    /// <summary>
    /// Valida se o campo contém uma data válida. Equivalente ao Checa_Data().
    /// </summary>
    public static bool ValidaData(TextBoxBase campo)
    {
        if (DateTime.TryParse(campo.Text, out _))
        {
            campo.BackColor = NormalColor;
            return true;
        }

        MessageBox.Show("Campo Inválido!!!, Por favor Redigite",
            "Mensagem de Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        campo.BackColor = ErrorColor;
        return false;
    }

    /// <summary>
    /// Valida se o campo é "S" ou "N". Equivalente ao Checa_Indicador().
    /// </summary>
    public static bool ValidaIndicador(TextBoxBase campo)
    {
        campo.Text = campo.Text.ToUpperInvariant();
        var valor = campo.Text.Trim();

        if (valor is "S" or "N")
        {
            campo.BackColor = NormalColor;
            return true;
        }

        MessageBox.Show("Opção S ou N, por favor redigite S ou N",
            "Mensagem de Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        campo.BackColor = ErrorColor;
        return false;
    }

    /// <summary>
    /// Valida se o campo contém um valor numérico. Equivalente ao Checa_Numerico().
    /// </summary>
    public static bool ValidaNumerico(TextBoxBase campo)
    {
        if (decimal.TryParse(campo.Text, out _))
        {
            campo.BackColor = NormalColor;
            return true;
        }

        MessageBox.Show("Campo Inválido!!!, Por favor Redigite",
            "Mensagem de Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        campo.BackColor = ErrorColor;
        return false;
    }

    /// <summary>
    /// Limpa todos os campos de um formulário cujo Tag != "NL".
    /// Equivalente ao Limpa_Tela() do VB6.
    /// </summary>
    public static void LimpaTela(Control campoFoco, Form formOrig)
    {
        formOrig.UseWaitCursor = true;

        foreach (Control ctrl in AllControls(formOrig))
        {
            if (ctrl is TextBoxBase or ComboBox && ctrl.Tag?.ToString() != "NL")
            {
                ctrl.Text = string.Empty;
                ctrl.BackColor = NormalColor;
            }
        }

        campoFoco.Focus();
        formOrig.UseWaitCursor = false;
    }

    /// <summary>
    /// Procura campos com fundo vermelho no formulário.
    /// Equivalente ao Procura_Vermelho().
    /// </summary>
    public static bool ProcuraVermelho(Form formOrig)
    {
        formOrig.UseWaitCursor = true;

        foreach (Control ctrl in AllControls(formOrig))
        {
            if (ctrl is TextBoxBase or ComboBox && ctrl.BackColor == ErrorColor)
            {
                MessageBox.Show("Corrija os campos em vermelho",
                    "Mensagem de Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                formOrig.UseWaitCursor = false;
                return false;
            }
        }

        formOrig.UseWaitCursor = false;
        return true;
    }

    /// <summary>
    /// Verifica se um campo obrigatório está preenchido.
    /// Equivalente ao Verifica_Tela().
    /// </summary>
    public static bool VerificaTela(TextBoxBase campo, string mensagem)
    {
        if (string.IsNullOrWhiteSpace(campo.Text))
        {
            MessageBox.Show($"Campo {mensagem.Trim()} é obrigatório, por favor digite",
                "Mensagem de Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            campo.BackColor = ErrorColor;
            campo.ForeColor = Color.White;
            return false;
        }

        campo.BackColor = NormalColor;
        campo.ForeColor = Color.Black;
        return true;
    }

    /// <summary>
    /// Valida todos os campos obrigatórios de uma vez, retornando
    /// false se algum estiver vazio (marcando-o em vermelho).
    /// </summary>
    public static bool ValidaCamposObrigatorios(Form form, params (TextBoxBase campo, string nome)[] campos)
    {
        bool todosValidos = true;

        foreach (var (campo, nome) in campos)
        {
            if (!VerificaTela(campo, nome))
                todosValidos = false;
        }

        return todosValidos;
    }

    /// <summary>
    /// Habilita ou desabilita controles com Tag = "S".
    /// Equivalente ao HabilitaObj().
    /// </summary>
    public static void HabilitaObjetos(bool habilitar, Form formOrig)
    {
        foreach (Control ctrl in AllControls(formOrig))
        {
            if (ctrl is TextBoxBase or ComboBox or Button or CheckBox)
            {
                if (ctrl.Tag?.ToString() == "S")
                    ctrl.Enabled = habilitar;
            }
        }
    }

    public static IEnumerable<Control> TodosControles(Control parent)
        => AllControls(parent);

    /// <summary>
    /// Seleciona todo o texto de um controle. Equivalente ao SelecionaObj().
    /// </summary>
    public static void SelecionaObjeto(TextBoxBase? objeto)
    {
        objeto?.SelectAll();
    }

    private static IEnumerable<Control> AllControls(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var grandChild in AllControls(child))
                yield return grandChild;
        }
    }
}
