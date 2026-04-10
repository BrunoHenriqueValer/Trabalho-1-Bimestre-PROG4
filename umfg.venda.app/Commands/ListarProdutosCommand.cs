using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands;

internal sealed class ListarProdutosCommand : AbstractCommand
{
    public override void Execute(object? parameter)
    {
        
        if (parameter is not MainWindowViewModel mainWindow)
        {
            MessageBox.Show("Erro ao abrir tela de produtos.");
            return;
        }

       
        ucListarProdutos.Show(mainWindow);
    }
}