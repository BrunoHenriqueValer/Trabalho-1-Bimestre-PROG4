using System;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPagamentoCommand : AbstractCommand
    {
        private readonly ReceberPedidoViewModel _vm;

        public ReceberPagamentoCommand(ReceberPedidoViewModel vm)
        {
            _vm = vm ?? throw new ArgumentNullException(nameof(vm));
        }

        public override bool CanExecute(object? parameter)
        {
            // Permite executar sempre, a validação será feita no ProcessarPagamento
            return true;
        }

        public override void Execute(object? parameter)
        {
            try
            {
                _vm.ProcessarPagamento();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao processar pagamento: {ex.Message}",
                              "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}