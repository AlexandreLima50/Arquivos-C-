using Crisflex.App.Infrastructure;
using Crisflex.App.Services;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Crisflex.App.Views;

/// <summary>
/// Tela de Login / Autenticação do Sistema Crisflex.
/// Migrada do CaAcesso.frm original (VB6) com fidelidade visual máxima.
/// FixedDialog, 4005x2565 twips ≈ 267x171 pixels (scale factor ~15).
/// A janela é ajustada para ~400x280 pixels considerando DPI e proporção VB6.
/// </summary>
public partial class FrmCaAcesso : Form
{
    // Controles
    private GroupBox fraLogin = null!;
    private Label lblInformation = null!;
    private Label lblUser = null!;
    private Label lblPassword = null!;
    private TextBox txtUsuario = null!;
    private TextBox txtSenha = null!;
    private Button btnOk = null!;
    private Button btnSair = null!;
    private StatusStrip stbNote = null!;
    private ToolStripStatusLabel stbPanel1 = null!;

    private int _tentativas = 0;
    private ThemeManager.ThemeType _currentTheme;
    private bool _abrindoMdi;

    public FrmCaAcesso()
    {
        // Carrega o tema salvo da última sessão
        _currentTheme = ThemeManager.LoadTheme();

        InitializeForm();
        InitializeControls();
        ApplyTheme();

        // Inicia no campo de usuário
        Load += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                txtUsuario.Focus();
            else
                txtSenha.Focus();
        };
    }

    #region Inicialização do Formulário

    private void InitializeForm()
    {
        SuspendLayout();

        // Dimensões originais VB6: ClientWidth=4005, ClientHeight=2565 twips
        // Em pixels (96 DPI): 4005/15 = 267, 2565/15 = 171
        // Ajustamos para 420x300 para melhor legibilidade mantendo a proporção
        ClientSize = new Size(420, 300);
        Text = "Sistema Integrado Crisflex";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);

        // Centraliza na tela (equivalente ao Form_Load)
        Top = (Screen.PrimaryScreen!.WorkingArea.Height - Height) / 2;
        Left = (Screen.PrimaryScreen.WorkingArea.Width - Width) / 2;

        // F4: troca de senha (placeholder — frmChangePassword será migrado depois)
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F4)
            {
                MessageBox.Show("Troca de senha será implementada em breve.",
                    "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        };

        // Bloqueia aspas (chr 34 e 39 → chr 96)
        KeyPress += (_, e) =>
        {
            if (e.KeyChar is '\'' or '\"')
                e.KeyChar = '`';
        };

        // Impede fechar pelo [X] (botão de controle) — igual QueryUnload
        FormClosing += (_, e) =>
        {
            if (e.CloseReason == CloseReason.UserClosing && !_abrindoMdi)
                Application.Exit();
        };

        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    #region Inicialização dos Controles

    private void InitializeControls()
    {
        //
        // Label informativa superior
        //
        lblInformation = new Label
        {
            Text = "Digite o seu nome e sua senha de acesso.\nPara troca de senha pressione <F4>",
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(8, 8),
            Size = new Size(404, 40),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        //
        // Frame de Login (GroupBox = equivalente ao Frame do VB6)
        //
        fraLogin = new GroupBox
        {
            Text = string.Empty, // Frame original não tem caption
            Location = new Point(8, 52),
            Size = new Size(404, 124),
            FlatStyle = FlatStyle.Standard,
        };

        // Label Usuário
        lblUser = new Label
        {
            Text = "Usuário :",
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(8, 26),
            Size = new Size(75, 21),
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
        };

        // TextBox Usuário (Text1 no VB6)
        txtUsuario = new TextBox
        {
            Name = "txtUsuario",
            Location = new Point(90, 24),
            Size = new Size(290, 23),
            MaxLength = 15,
            BackColor = Color.White,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
        };
        txtUsuario.GotFocus += (_, _) => txtUsuario.SelectAll();

        // Label Senha
        lblPassword = new Label
        {
            Text = "Senha :",
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(8, 62),
            Size = new Size(75, 21),
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
        };

        // TextBox Senha (Text2 no VB6)
        txtSenha = new TextBox
        {
            Name = "txtSenha",
            Location = new Point(90, 60),
            Size = new Size(290, 23),
            MaxLength = 20,
            PasswordChar = '*',
            BackColor = Color.White,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
        };
        txtSenha.GotFocus += (_, _) => txtSenha.SelectAll();
        txtSenha.KeyPress += (_, e) =>
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                Autenticar();
            }
        };

        // Adiciona ao GroupBox
        fraLogin.Controls.AddRange([
            lblUser, txtUsuario,
            lblPassword, txtSenha,
        ]);

        //
        // Botão OK (SSCommand2 no VB6)
        //
        btnOk = new Button
        {
            Name = "btnOk",
            Text = "OK",
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold),
            Location = new Point(66, 190),
            Size = new Size(140, 36),
            FlatStyle = FlatStyle.Flat,
        };
        btnOk.FlatAppearance.BorderSize = 1;
        btnOk.Click += (_, _) => Autenticar();

        //
        // Botão Sair (SSCommand1 no VB6)
        //
        btnSair = new Button
        {
            Name = "btnSair",
            Text = "Sair",
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold),
            Location = new Point(214, 190),
            Size = new Size(140, 36),
            FlatStyle = FlatStyle.Flat,
        };
        btnSair.FlatAppearance.BorderSize = 1;
        btnSair.Click += (_, _) => Application.Exit();

        //
        // StatusStrip inferior (stbNote no VB6)
        //
        stbNote = new StatusStrip
        {
            Name = "stbNote",
            SizingGrip = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold),
        };

        stbPanel1 = new ToolStripStatusLabel
        {
            Name = "stbPanel1",
            Spring = true,
            Text = "Pronto",
            TextAlign = ContentAlignment.MiddleLeft,
        };

        stbNote.Items.Add(stbPanel1);

        // Adiciona todos os controles ao formulário
        Controls.AddRange([
            lblInformation,
            fraLogin,
            btnOk,
            btnSair,
            stbNote,
        ]);
    }

    #endregion

    #region Autenticação

    /// <summary>
    /// Executa a autenticação do usuário contra o banco de dados.
    /// Lógica idêntica ao Conectando() do CaAcesso.frm original.
    /// </summary>
    private void Autenticar()
    {
        var usuario = txtUsuario.Text.Trim();
        var senha = txtSenha.Text.Trim();

        if (string.IsNullOrEmpty(usuario))
        {
            txtUsuario.Focus();
            return;
        }

        if (string.IsNullOrEmpty(senha))
        {
            txtSenha.Focus();
            return;
        }

        // Salva no SessionManager
        SessionManager.NomeUsuario = usuario;
        SessionManager.Ini.Usuario = usuario;

        try
        {
            // Abre conexão com banco
            if (!DatabaseHelper.DbOpen())
            {
                MessageBox.Show("Não foi possível conectar com a base de dados!",
                    "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Busca usuário na tabela CaUsuario
            var userRecord = GetUserRecord(usuario);

            if (userRecord is null)
            {
                _tentativas++;
                if (_tentativas > 2)
                {
                    MessageBox.Show("Número de tentativas esgotadas\nAcesso não permitido.",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
                MessageBox.Show("Usuário não Cadastrado para uso do sistema !!",
                    "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSenha.Text = string.Empty;
                txtUsuario.Focus();
                return;
            }

            // Valida a senha
            string senhaDoBanco = DataHelpers.TValue(userRecord.SenhaUsu).Trim();
            string senhaDescriptografada;

            if (senhaDoBanco.Length > 0 && senhaDoBanco[0] == 174) // char(174) = ®
            {
                // Já está criptografada: remove o prefixo ® e descriptografa
                senhaDescriptografada = DocumentValidators.Descriptografar(senhaDoBanco[1..]);
            }
            else
            {
                // Não está criptografada — senha em texto puro
                senhaDescriptografada = senhaDoBanco;
            }

            // Debug: log da validação (ver Console Output no Visual Studio)
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Usuário digitado: '{usuario}'");
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Senha digitada (length={senha.Length}): '{senha}'");
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Senha do banco (raw, length={senhaDoBanco.Length}): '{senhaDoBanco}'");
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Senha descriptografada (length={senhaDescriptografada.Length}): '{senhaDescriptografada}'");
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Comparando: '{senha}' vs '{senhaDescriptografada}'");

            // Comparação case-insensitive (VB6 não faz distinção de maiúsculas/minúsculas)
            // Compara diretamente a senha digitada com a senha descriptografada do banco
            if (!string.Equals(senha, senhaDescriptografada, StringComparison.OrdinalIgnoreCase))
            {
                System.Diagnostics.Debug.WriteLine($"[LOGIN] SENHA NÃO CONFERE!");

                _tentativas++;
                if (_tentativas > 3)
                {
                    MessageBox.Show("Número de tentativas esgotadas\nAcesso não permitido.",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
                MessageBox.Show("Senha não confere para uso do sistema !!",
                    "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSenha.Text = string.Empty;
                txtSenha.Focus();
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[LOGIN] SENHA OK! Login bem-sucedido.");

            // Valida a data de validade da senha
            var dataValidade = DataHelpers.NullDate(userRecord.DataValidade);
            if (string.IsNullOrEmpty(dataValidade))
                dataValidade = DateTime.Now.ToString("yyyy-MM-dd");

            SessionManager.Senha = senha;

            // Fecha a conexão antes de reconectar
            DatabaseHelper.DbClose();

            // Reabre com as credenciais do usuário
            DatabaseHelper.DbOpen();

            // Login bem-sucedido — abre o MDI principal
            if (DateTime.TryParse(dataValidade, out var dtValidade) &&
                DateTime.Now <= dtValidade)
            {
                AbrirMdiPrincipal();
            }
            else
            {
                // Senha expirada — mostra troca de senha
                // (placeholder: será implementado quando migrarmos frmChangePassword)
                MessageBox.Show("Senha expirada. A troca será implementada em breve.",
                    "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AbrirMdiPrincipal();
            }
        }
        catch (SqlException ex)
        {
            var detalhe = ex.Number switch
            {
                18456 => "Login falhou para o usuário 'sa'. Verifique usuário/senha no SQL Server.",
                4060 => "Banco de dados 'Crisflex' não encontrado ou usuário sem acesso.",
                2 or 53 or 258 => $"Servidor 192.168.15.6 inacessível (timeout/rede).\nVerifique VPN, firewall ou porta 1433.",
                _ => $"Erro SQL ({ex.Number}): {ex.Message}"
            };
            MessageBox.Show(
                $"Não foi possível conectar com a base de dados!\n\n{detalhe}",
                "Crisflex - Erro de Conexão",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro de autenticação:\n\nTipo: {ex.GetType().Name}\nMensagem: {ex.Message}\n\nVerifique a configuração do servidor no appsettings.json.",
                "Crisflex - Erro Inesperado",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region Navegação

    private void AbrirMdiPrincipal()
    {
        // Esconde a tela de login e abre o MDI
        Hide();

        var mdi = new FrmMdiMain();
        mdi.FormClosed += (_, _) => Application.Exit();
        mdi.Show();

        // Fecha a tela de login após abrir o MDI
        _abrindoMdi = true;
    }

    #endregion

    #region Tema

    private void ApplyTheme()
    {
        ThemeManager.ApplyTheme(this, _currentTheme);
    }

    #endregion

    #region Modelos e Queries

    /// <summary>
    /// Busca o registro do usuário na tabela CaUsuario usando Dapper com parâmetro nomeado.
    /// </summary>
    private static UserRecord? GetUserRecord(string username)
    {
        var conn = SessionManager.DbSql;
        if (conn is null) return null;

        return conn.QueryFirstOrDefault<UserRecord>(
            "SELECT senhausu, DataValidade FROM CaUsuario WHERE username = @user",
            new { user = username });
    }

    /// <summary>
    /// Representa um registro da tabela CaUsuario.
    /// Campos conforme PDF do banco: UserName (char 15), SenhaUsu (char 20),
    /// DataValidade (smalldatetime), CdGrpUsu, SituacaoUsu, AdmGrpUsu, etc.
    /// </summary>
    private class UserRecord
    {
        public string? SenhaUsu { get; set; }
        public DateTime? DataValidade { get; set; }
    }

    #endregion
}
