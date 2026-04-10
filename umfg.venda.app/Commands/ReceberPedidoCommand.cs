using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.UserControls;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPedidoCommand : AbstractCommand
    {
        // VALIDA SE TEM ITENS NO PEDIDO
        public override bool CanExecute(object? parameter)
        {
            if (parameter is not ListarProdutosViewModel vm)
                return false;

            // Verifica se o pedido existe e possui produtos
            return vm.Pedido != null &&
                   vm.Pedido.Produtos != null &&
                   vm.Pedido.Produtos.Count > 0 &&
                   vm.Pedido.Total > 0;
        }

        public override void Execute(object? parameter)
        {
            var vm = parameter as ListarProdutosViewModel;

            if (vm is null)
            {
                MessageBox.Show("Parâmetro obrigatório não informado! Verifique.",
                              "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // SEGURANÇA EXTRA (caso CanExecute falhe)
            if (vm.Pedido == null || vm.Pedido.Produtos == null || vm.Pedido.Produtos.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um item ao pedido antes de continuar.",
                              "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //NAVEGAÇÃO PARA TELA DE RECEBIMENTO
            ucReceberPedido.Exibir(vm.MainWindow, vm.Pedido);
        }
    }
}