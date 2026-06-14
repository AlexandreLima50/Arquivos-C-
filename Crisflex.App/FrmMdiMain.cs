using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Crisflex.App.Services;
using Crisflex.App.Views;

namespace Crisflex.App;

/// <summary>
/// Formulário MDI principal do sistema Crisflex ERP.
/// Replica fielmente a estrutura de menus do mdiMain.frm original (VB6).
/// </summary>
public partial class FrmMdiMain : Form
{
    private MenuStrip mnuMain = null!;
    private StatusStrip stbNote = null!;
    private ToolStripStatusLabel stbPanel1 = null!;
    private ToolStripStatusLabel stbPanel2 = null!;
    private ToolStripStatusLabel stbPanel3 = null!;
    private ToolStripStatusLabel stbPanel4 = null!;
    private ToolStripStatusLabel stbPanel5 = null!;
    private ThemeManager.ThemeType _currentTheme;

    public FrmMdiMain()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        InitializeMenus();
        InitializeStatusBar();
        ApplyTheme(_currentTheme);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        ClientSize = new Size(1264, 861);
        IsMdiContainer = true;
        MinimumSize = new Size(800, 600);
        Name = "FrmMdiMain";
        StartPosition = FormStartPosition.WindowsDefaultBounds;
        Text = "Crisflex versão 4.04";
        WindowState = FormWindowState.Maximized;
        Load += FrmMdiMain_Load;

        ResumeLayout(false);
    }

    /// <summary>
    /// CORREÇÃO UNIVERSAL DE SCROLLS MDI: Intercepta o layout e o painel cinza de fundo,
    /// impedindo nativamente o surgimento automático das barras de rolagem.
    /// </summary>
    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        // Localiza o controle interno que gerencia os formulários filhos
        foreach (Control c in this.Controls)
        {
            if (c is MdiClient mdiClient)
            {
                // Força o contêiner interno a se reajustar milimetricamente às bordas úteis,
                // matando o overflow invisível que gera as barras de rolagem horizontais e verticais!
                mdiClient.PerformLayout();
                mdiClient.Invalidate();
            }
        }
    }

    #region Inicialização do StatusStrip
    private void InitializeStatusBar()
    {
        stbNote = new StatusStrip
        {
            Name = "stbNote",
            SizingGrip = true,
            Font = new Font("Tahoma", 9f, FontStyle.Regular),
        };
        stbPanel1 = new ToolStripStatusLabel
        {
            Name = "stbPanel1",
            Spring = true,
            Text = "Pronto",
            TextAlign = ContentAlignment.MiddleLeft,
        };
        stbPanel2 = new ToolStripStatusLabel
        {
            Name = "stbPanel2",
            AutoSize = true,
            Text = "Máquina: " + Environment.MachineName,
            BorderSides = ToolStripStatusLabelBorderSides.Left,
        };
        stbPanel3 = new ToolStripStatusLabel
        {
            Name = "stbPanel3",
            AutoSize = true,
            Text = "Usuário: admin",
            BorderSides = ToolStripStatusLabelBorderSides.Left,
        };
        stbPanel4 = new ToolStripStatusLabel
        {
            Name = "stbPanel4",
            AutoSize = true,
            Text = DateTime.Now.ToString("dd/MM/yyyy"),
            BorderSides = ToolStripStatusLabelBorderSides.Left,
        };
        stbPanel5 = new ToolStripStatusLabel
        {
            Name = "stbPanel5",
            AutoSize = true,
            Text = DateTime.Now.ToString("HH:mm"),
            BorderSides = ToolStripStatusLabelBorderSides.Left,
        };
        stbNote.Items.AddRange([
            stbPanel1,
            stbPanel2,
            stbPanel3,
            stbPanel4,
            stbPanel5,
        ]);
        Controls.Add(stbNote);
    }
    #endregion

    #region Inicialização dos Menus (IDÊNTICO ao VB6 mdiMain.frm)
    private void InitializeMenus()
    {
        mnuMain = new MenuStrip
        {
            Name = "mnuMain",
            Font = new Font("Tahoma", 9f, FontStyle.Regular),
            Dock = DockStyle.Top,
            GripMargin = Padding.Empty,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            RenderMode = ToolStripRenderMode.Professional,
        };

        // ─── 1. Adm. Sistema ────────────────────────────────────────
        var mnuAdmSistema = NewMenu("mnuAdmSistema", "&Adm. Sistema", null,
            NewItem("mnuEmpresa", "Empresa", OnEmpresaClick),
            NewItem("mnuSetor", "Setor", OnSetorClick),
            NewItem("mnuUsuario", "Usuário"),
            NewItem("mnuUsuariosAcesso", "Usuários Acesso"),
            NewItem("mnuUsuariosGrupo", "Usuários Grupo"),
            NewItem("mnuUnidadeMedida", "Unidade de Medida", OnUnidadeMedidaClick),
            NewItem("mnuControleAcessoPlanoProducao", "Controle Acesso do Plano de Produção"),
            NewItem("mnuControleAcessoSolicitacaoCompras", "Controle Acesso na Solicitação de Compras"),
            NewItem("mnuControleGravacaoProdutos", "Controle Gravação de Produtos"),
            NewSeparator(),
            NewItem("mnuEstagioNFFaturamento", "Estágio da NF Faturamento"),
            NewItem("mnuEstagioNFRecebimento", "Estágio da NF Recebimento"),
            NewItem("mnuEstagioCotacao", "Estágio de Cotação"),
            NewItem("mnuEstagioPedidosCompras", "Estágio de Pedidos Compras"),
            NewItem("mnuEstagioPedidosVendas", "Estágio de Pedidos Vendas"),
            NewItem("mnuEstagioSolicitacao", "Estágio de Solicitação"),
            NewSeparator(),
            NewItem("mnuTipoMovimento", "Tipo Movimento Estoque"),
            NewItem("mnuTipoMovPro", "Tipo Movimento Produto"),
            NewItem("mnuTipoPlanoProducao", "Tipo Plano de Produção"),
            NewSeparator(),
            NewItem("mnuVisualizarLogger", "Visualizar Logger"),
            NewSeparator(),
            NewItem("frmMarcacoes", "Marcações")
        );

        // ─── 2. Treinamento ─────────────────────────────────────────
        var mnuTreinamento = NewMenu("mnuTreinamento", "&Treinamento", null,
            NewItem("mnuEntidades", "Entidades"),
            NewItem("mnuCargo", "Cargo"),
            NewItem("mnuCargoxCurso", "Cargo x Curso"),
            NewItem("mnuCursos", "Cursos"),
            NewItem("mnuCursoxCargo", "Curso x Cargo"),
            NewItem("mnuCursosLista", "Cursos Lista"),
            NewItem("mnuCursosAprovacao", "Cursos Aprovação"),
            NewItem("mnuFuncionario", "Funcionário"),
            NewItem("mnuPlanejamentoNecessidades", "Planejamento Necessidades"),
            NewItem("mnuPlanejamentoCursos", "Planejamento Cursos"),
            NewSeparator(),
            NewMenu("mnuAvaliacaoEficacia", "Avaliação Eficácia", null,
                NewItem("mnuPorFuncionario", "por Funcionário"),
                NewItem("mnuPorAvaliador", "por Avaliador")
            )
        );

        // ─── 3. Financeiro ──────────────────────────────────────────
        var mnuFinanceiro = NewMenu("mnuFinanceiro", "&Financeiro", null,
            NewItem("mnuCotacaoMoeda", "Cotação Moeda"),
            NewItem("mnuClassificacaoFiscal", "Classificação Fiscal - NCM"),
            NewItem("mnuNaturezaOperacao", "Natureza da Operação"),
            NewItem("opCEST", "CEST"),
            NewItem("mnuOperacaoFiscal", "Operação Fiscal"),
            NewItem("mnuICMporUnidadeFederativa", "ICM por Unidade Federativa"),
            NewSeparator(),
            NewMenu("mnuContasPagar", "Contas a Pagar", null,
                NewItem("mnuDuplicatasPagar", "Duplicatas a Pagar", OnDuplicataPagarClick),
                NewItem("MnuCtrCheques", "Ctr Cheques"),
                NewItem("mnuRelacaoChequesBanco", "Relação de Cheques por Banco"),
                NewItem("opFiDupPagBco", "Lançamento Taxas Bancárias")
            ),
            NewMenu("mnuContasReceber", "Contas a Receber", null,
                NewItem("mnuDuplicatasClientes", "Duplicatas de Clientes", OnDuplicataReceberClick),
                NewItem("mnuDuplicatasClientes1", "Duplicatas (31/03/2009)")
            ),
            NewMenu("mnuContabilidade", "Contabilidade", null,
                NewItem("mnuPlanoContas", "Plano de Contas")
            ),
            NewMenu("mnuFluxoCaixa", "Fluxo de Caixa", null,
                NewItem("mnuBancos", "Bancos", OnBancoClick)
            )
        );

        // ─── 4. Manutenção ──────────────────────────────────────────
        var mnuManutencao = NewMenu("mnuManutencao", "&Manutenção", null,
            NewItem("mnuOcorrencia", "Ocorrência"),
            NewItem("mnuEquipamentos", "Equipamentos"),
            NewItem("mnuEventos", "Eventos"),
            NewItem("mnuTipoSolicitacao", "Tipo Solicitação"),
            NewItem("mnuSolicitacaoOcorrencia", "Solicitação Ocorrência"),
            NewItem("mnuAprovacao", "Aprovação"),
            NewItem("mnuExecucao", "Execução"),
            NewSeparator(),
            NewItem("mnuRelatorio", "Relatório")
        );

        // ─── 5. Produção ────────────────────────────────────────────
        var mnuProducao = NewMenu("mnuProducao", "&Produção", null,
            NewItem("mnuControleEstoqueSetor", "Ctrl Estoque Setor"),
            NewItem("opMtMovZeraInv", "Zera Estoque no Setor"),
            NewItem("opMtMovEstInv", "Fechamento Inventário p/Setor"),
            NewSeparator(),
            NewItem("opEtqPesagem", "Etiqueta Pesagem"),
            NewItem("opSaidaPesagem", "Saída Pesagem"),
            NewItem("opEtqAceleracao", "Produção Massa Acelerada"),
            NewItem("opTransMisturaExtrusao", "Transferência Mistura Extrusão"),
            NewSeparator(),
            NewItem("mnuLancamentoProducao", "Lançamento de Produção", OnLancamentoProducaoClick),
            NewItem("opPCP", "Planejamento de Produção", OnPlanejamentoProducaoClick),
            NewItem("opFormula", "Fórmula", OnFormulaClick),
            NewItem("opFichaTecnica", "Ficha Técnica do Produto", OnFichaTecnicaClick),
            NewSeparator(),
            NewItem("opPlanoProducao", "Plano Produção Compostos", OnPlanoProducaoClick),
            NewSeparator(),
            NewItem("opMovEstoque", "Movimento de Estoque", OnMovEstoqueClick),
            NewSeparator(),
            NewItem("opImportarXML", "Importar XML Entrada", OnImportarXMLClick)
        );
        // ─── 6. Comercial / Vendas ──────────────────────────────────
        var mnuComercial = NewMenu("mnuComercial", "&Comercial", null,
            NewItem("mnuClientes", "Clientes", OnClienteClick),
            NewItem("mnuProdutos", "Produtos", OnProdutoClick),
            NewSeparator(),
            NewItem("mnuPedido", "Pedido", OnPedidoClick),
            NewItem("mnuNotaFiscal", "Nota Fiscal", OnNotaFiscalClick)
        );

        // ─── 7. Temas ───────────────────────────────────────────────
        var mnuTemas = NewMenu("mnuTemas", "&Temas", null,
            NewItem("mnuTemaClaro", "Tema Claro", OnTemaClaroClick),
            NewItem("mnuTemaEscuro", "Tema Escuro", OnTemaEscuroClick),
            NewItem("mnuTemaPersonalizado", "Tema Personalizado (Azul Petróleo)", OnTemaPersonalizadoClick)
        );

        // ─── 8. Sair ────────────────────────────────────────────────
        var mnuSair = NewMenu("mnuSair", "&Sair", null,
            NewItem("mnuSairSistema", "Sair do Sistema", (_, _) => Application.Exit())
        );

        mnuMain.Items.AddRange([
            mnuAdmSistema,
            mnuTreinamento,
            mnuFinanceiro,
            mnuManutencao,
            mnuProducao,
            mnuComercial,
            mnuTemas,
            mnuSair,
        ]);
        MainMenuStrip = mnuMain;
        Controls.Add(mnuMain);
    }
    #endregion

    #region Helpers de Construção de Menus
    private static ToolStripMenuItem NewMenu(string name, string text, EventHandler? onClick, params ToolStripItem[] items)
    {
        var menu = new ToolStripMenuItem
        {
            Name = name,
            Text = text,
        };
        if (onClick is not null) menu.Click += onClick;
        if (items.Length > 0) menu.DropDownItems.AddRange(items);
        return menu;
    }

    private static ToolStripMenuItem NewItem(string name, string text, EventHandler? onClick = null)
    {
        var item = new ToolStripMenuItem
        {
            Name = name,
            Text = text,
        };
        if (onClick is not null) item.Click += onClick;
        return item;
    }

    private static ToolStripSeparator NewSeparator()
    {
        return new ToolStripSeparator();
    }
    #endregion

    #region Método Universal de Abertura de Janelas Filhas (CORRIGIDO)
    private void AbrirJanela<TForm>() where TForm : Form, new()
    {
        // Verifica se a janela já está aberta no contêiner MDI
        var janelaExistente = this.MdiChildren.OfType<TForm>().FirstOrDefault();
        if (janelaExistente is not null)
        {
            janelaExistente.Activate();
            janelaExistente.WindowState = FormWindowState.Maximized;
            return;
        }

        // CORREÇÃO VISUAL CRUCIAL: Instancia a janela no modo Normal primeiro
        var form = new TForm
        {
            MdiParent = this,
            StartPosition = FormStartPosition.Manual,
        };

        // VINCULA O MONITOR DA BARRA ESCURA: Toda vez que esta janela mudar de tamanho,
        // o Main vai garantir que a barra seja pintada de escuro no milissegundo certo!
        PrepareMdiChildBounds(form);
        form.SizeChanged += JanelaFilha_SizeChanged;

        // Exibe a janela no tamanho menor nativo dela primeiro

        // Maximiza imediatamente após ser desenhada para registrar o cache de tamanho menor
        form.WindowState = FormWindowState.Maximized;
        form.Show();
        ThemeManager.ApplyTheme(form, _currentTheme);
    }

    // Executa no exato instante em que o Windows recria a barra de título ao restaurar a janela
    private void PrepareMdiChildBounds(Form form)
    {
        const int offset = 30;
        var clientSize = GetMdiClientSize();
        var maxWidth = Math.Max(300, clientSize.Width - (offset * 2));
        var maxHeight = Math.Max(220, clientSize.Height - (offset * 2));

        form.WindowState = FormWindowState.Normal;
        form.Location = new Point(offset, offset);
        form.Size = new Size(
            Math.Min(form.Width, maxWidth),
            Math.Min(form.Height, maxHeight));
    }

    private Size GetMdiClientSize()
    {
        foreach (Control control in Controls)
            if (control is MdiClient mdiClient)
                return mdiClient.ClientSize;

        return ClientSize;
    }

    private void JanelaFilha_SizeChanged(object? sender, EventArgs e)
    {
        if (sender is Form formFilho)
        {
            // Força a API do Windows (DWM) a pintar a barra de título superior de grafite escuro
            ThemeManager.ApplyTheme(formFilho, _currentTheme);

            // Força o contêiner a recalcular o espaço e sumir com os scrolls fantasmas
            this.PerformLayout();
        }
    }
    #endregion

    #region Handlers de Click dos Menus
    private void OnEmpresaClick(object? sender, EventArgs e) => AbrirJanela<FrmBsEmp>();
    private void OnSetorClick(object? sender, EventArgs e) => AbrirJanela<FrmBsSetor>();
    private void OnUnidadeMedidaClick(object? sender, EventArgs e) => AbrirJanela<FrmBsUndMed>();
    private void OnBancoClick(object? sender, EventArgs e) => AbrirJanela<FrmFiBanco>();
    private void OnDuplicataPagarClick(object? sender, EventArgs e) => AbrirJanela<FrmFiDupPag>();
    private void OnDuplicataReceberClick(object? sender, EventArgs e) => AbrirJanela<FrmFiDupRec>();
    private void OnClienteClick(object? sender, EventArgs e) => AbrirJanela<FrmCmCliente>();
    private void OnProdutoClick(object? sender, EventArgs e) => AbrirJanela<FrmCmProduto>();
    private void OnPedidoClick(object? sender, EventArgs e) => AbrirJanela<FrmCmPedido>();
    private void OnNotaFiscalClick(object? sender, EventArgs e) => AbrirJanela<FrmCmNF>();
    private void OnFormulaClick(object? sender, EventArgs e) => AbrirJanela<FrmEpFormula>();
    private void OnFichaTecnicaClick(object? sender, EventArgs e) => AbrirJanela<FrmEpFicTec>();
    private void OnPlanoProducaoClick(object? sender, EventArgs e) => AbrirJanela<FrmEpPlaCom>();
    private void OnMovEstoqueClick(object? sender, EventArgs e) => AbrirJanela<FrmMtMovEst>();
    private void OnImportarXMLClick(object? sender, EventArgs e) => AbrirJanela<FrmRcImportarXML>();
    private void OnLancamentoProducaoClick(object? sender, EventArgs e) => AbrirJanela<FrmPrApo01>();
    private void OnPlanejamentoProducaoClick(object? sender, EventArgs e) => AbrirJanela<FrmPrPlan01>();
    #endregion

    #region Handlers de Temas
    private void OnTemaClaroClick(object? sender, EventArgs e)
    {
        _currentTheme = ThemeManager.ThemeType.Light;
        ThemeManager.SaveTheme(_currentTheme);
        ApplyTheme(_currentTheme);
    }

    private void OnTemaEscuroClick(object? sender, EventArgs e)
    {
        _currentTheme = ThemeManager.ThemeType.Dark;
        ThemeManager.SaveTheme(_currentTheme);
        ApplyTheme(_currentTheme);
    }

    private void OnTemaPersonalizadoClick(object? sender, EventArgs e)
    {
        _currentTheme = ThemeManager.ThemeType.Custom;
        ThemeManager.SaveTheme(_currentTheme);
        ApplyTheme(_currentTheme);
    }

    private void ApplyTheme(ThemeManager.ThemeType themeType)
    {
        ThemeManager.ApplyTheme(this, themeType);
    }
    #endregion

    private void FrmMdiMain_Load(object? sender, EventArgs e)
    {
    }
}
