using Crisflex.App.Views;

namespace Crisflex.App;

static class Program
{
    /// <summary>
    ///  Ponto de entrada principal do sistema Crisflex.
    ///  Abre diretamente a tela de login (FrmCaAcesso).
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new FrmCaAcesso());
    }
}