using System;
using System.Collections.ObjectModel;
using System.Linq;
using umfg.venda.app.Abstracts;

namespace umfg.venda.app.Models
{
    internal sealed class PedidoModel : AbstractModel
    {
        private Guid _id = Guid.NewGuid();
        private decimal _total = 0.0m;
        private ObservableCollection<ProdutoModel> _produtos = [];

        public Guid Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        public decimal Total
        {
            get
            {
                // Calcula automaticamente quando acessado
                _total = Produtos?.Sum(p => p?.Valor ?? 0) ?? 0;
                return _total;
            }
            set => SetField(ref _total, value);
        }

        public ObservableCollection<ProdutoModel> Produtos
        {
            get => _produtos;
            set => SetField(ref _produtos, value);
        }
    }
}