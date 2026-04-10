using System;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;
using umfg.venda.app.UserControls;

namespace umfg.venda.app.ViewModels
{
    internal sealed class MainWindowViewModel : AbstractViewModel, IObserver
    {
        private UserControl _userControl;
        private PedidoModel _pedidoAtual;

        public UserControl UserControl
        {
            get => _userControl;
            set => SetField(ref _userControl, value);
        }

        public PedidoModel PedidoAtual
        {
            get => _pedidoAtual;
            set => SetField(ref _pedidoAtual, value);
        }

        public ListarProdutosCommand ListarProdutos { get; private set; } = new();

        // Propriedade para controlar se pode navegar para o recebimento
        private bool _podeNavegarParaRecebimento;
        public bool PodeNavegarParaRecebimento
        {
            get => _podeNavegarParaRecebimento;
            set => SetField(ref _podeNavegarParaRecebimento, value);
        }

        public MainWindowViewModel() : base("UMFG - Tela Principal")
        {
            PedidoAtual = new PedidoModel();
            PedidoAtual.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(PedidoModel.Produtos))
                    AtualizarNavegacaoRecebimento();
            };
        }

        private void AtualizarNavegacaoRecebimento()
        {
            PodeNavegarParaRecebimento = PedidoAtual?.Produtos?.Count > 0;
        }

        public void Update(ISubject subject)
        {
            if (subject is ListarProdutosViewModel listarProdutosVM)
            {
                UserControl = listarProdutosVM.UserControl;
                // Atualiza o pedido com os produtos selecionados
                if (listarProdutosVM.Pedido != null)
                    PedidoAtual = listarProdutosVM.Pedido;
            }

            if (subject is ReceberPedidoViewModel receberPedidoVM)
            {
                UserControl = receberPedidoVM.UserControl;
                // Passa o pedido atual para o ReceberPedidoViewModel
                receberPedidoVM.Pedido = PedidoAtual;
            }
        }

        public void LimparPedidoAtual()
        {
            PedidoAtual = new PedidoModel();
            AtualizarNavegacaoRecebimento();
        }

        public void NavegarParaMain()
        {
            // Navega de volta para a tela principal (listagem de produtos)
            ucListarProdutos.Show(this);
        }
    }
}