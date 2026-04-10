using System;
using System.Linq;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Models;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class AdicionarProdutoPedidoCommand : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            var vm = parameter as ListarProdutosViewModel;

            if (vm is null)
            {
                MessageBox.Show("Parâmetro obrigatório não foi informado", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (vm.Pedido is null)
            {
                MessageBox.Show("Pedido não foi criado corretamente! Verifique.", "Erro",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (vm.ProdutoSelecionado is null)
            {
                MessageBox.Show("Nenhum produto selecionado! Verifique.", "Aviso",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox
                .Show($"Deseja realmente incluir '{vm.ProdutoSelecionado.Descricao}' no carrinho?",
                      "Confirmar produto", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (!MessageBoxResult.Yes.Equals(result))
            {
                return;
            }

            // Criar uma cópia do produto
            var novoProduto = new ProdutoModel
            {
                Id = vm.ProdutoSelecionado.Id,
                Referencia = vm.ProdutoSelecionado.Referencia,
                Descricao = vm.ProdutoSelecionado.Descricao,
                Valor = vm.ProdutoSelecionado.Valor,
                Imagem = vm.ProdutoSelecionado.Imagem
            };

            // Adicionar ao pedido
            vm.Pedido.Produtos.Add(novoProduto);

            // Atualizar o total do pedido
            vm.Pedido.Total = vm.Pedido.Produtos.Sum(x => x.Valor);

            // Atualizar TemItens (agora sem OnPropertyChanged)
            vm.AtualizarTemItens();

            MessageBox.Show($"Produto '{vm.ProdutoSelecionado.Descricao}' adicionado ao carrinho!\n" +
                           $"Total do pedido: R$ {vm.Pedido.Total:F2}",
                           "Produto adicionado", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public override bool CanExecute(object? parameter)
        {
            var vm = parameter as ListarProdutosViewModel;
            return vm != null && vm.ProdutoSelecionado != null;
        }
    }
}