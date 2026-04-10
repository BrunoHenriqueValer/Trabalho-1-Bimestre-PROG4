using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private UserControl _userControl;

        private string _numeroCartao = string.Empty;
        private string _cvv = string.Empty;
        private string _dataValidade = string.Empty; // MM/yyyy
        private string _nomeCartao = string.Empty;
        private int _tipoCartaoSelecionado = 0; // 0 = Selecione, 1 = Crédito, 2 = Débito

        public UserControl UserControl
        {
            get => _userControl;
            set => SetField(ref _userControl, value);
        }

        public string NumeroCartao
        {
            get => _numeroCartao;
            set => SetField(ref _numeroCartao, value);
        }

        public string CVV
        {
            get => _cvv;
            set => SetField(ref _cvv, value);
        }

        public string DataValidade
        {
            get => _dataValidade;
            set => SetField(ref _dataValidade, value);
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set => SetField(ref _nomeCartao, value);
        }

        public int TipoCartaoSelecionado
        {
            get => _tipoCartaoSelecionado;
            set => SetField(ref _tipoCartaoSelecionado, value);
        }

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        // Propriedade para calcular o total do pedido
        public decimal TotalPedido => Pedido?.Total ?? 0;

        // COMMAND DO BOTÃO RECEBER
        public ReceberPagamentoCommand ReceberCommand { get; private set; }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido)
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));

            ReceberCommand = new ReceberPagamentoCommand(this);

            Add(observer);
        }

        
        public void ProcessarPagamento()
        {
            List<string> erros = new();

            // 1. Validar Tipo de Cartão
            if (TipoCartaoSelecionado == 0)
                erros.Add("❌ Selecione um tipo de cartão (Crédito ou Débito).");

            // 2. Validar Nome do Cartão
            if (string.IsNullOrWhiteSpace(NomeCartao))
                erros.Add("❌ Nome do titular do cartão é obrigatório.");
            else if (NomeCartao.Length < 3)
                erros.Add("❌ Nome do titular deve ter pelo menos 3 caracteres.");
            else if (!Regex.IsMatch(NomeCartao, @"^[a-zA-ZÀ-ÿ\s]+$"))
                erros.Add("❌ Nome do titular deve conter apenas letras.");

            // 3. Validar Número do Cartão
            if (string.IsNullOrWhiteSpace(NumeroCartao))
                erros.Add("❌ Número do cartão é obrigatório.");
            else if (!ValidarCartao(NumeroCartao))
                erros.Add("❌ Número do cartão inválido. Verifique os dígitos.");

            // 4. Validar CVV
            if (string.IsNullOrWhiteSpace(CVV))
                erros.Add("❌ Código CVV é obrigatório.");
            else if (!ValidarCVV(CVV))
                erros.Add("❌ CVV deve conter exatamente 3 dígitos numéricos.");

            // 5. Validar Data de Validade
            if (string.IsNullOrWhiteSpace(DataValidade))
                erros.Add("❌ Data de validade é obrigatória.");
            else if (!ValidarData(DataValidade))
                erros.Add("❌ Data de validade inválida ou cartão expirado. Use o formato MM/yyyy.");

            // Se houver erros, mostra todos
            if (erros.Count > 0)
            {
                MessageBox.Show(string.Join("\n", erros), "Erros de Validação",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //  TUDO CERTO - PAGAMENTO REALIZADO COM SUCESSO
            string tipoCartao = TipoCartaoSelecionado == 1 ? "Crédito" : "Débito";
            string numeroMascarado = MascararNumeroCartao(NumeroCartao);

            MessageBox.Show(
                $"✅ PAGAMENTO REALIZADO COM SUCESSO!\n\n" +
                $"├─ Tipo: {tipoCartao}\n" +
                $"├─ Titular: {NomeCartao.ToUpper()}\n" +
                $"├─ Cartão: {numeroMascarado}\n" +
                $"├─ Validade: {DataValidade}\n" +
                $"└─ Valor total: R$ {TotalPedido:F2}\n\n" +
                $"Obrigado pela preferência!",
                "Sucesso no Pagamento",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            //  VOLTA PARA TELA PRINCIPAL (MENU PRINCIPAL)
            FinalizarPedido();
        }

        
        private void FinalizarPedido()
        {
            // Tenta obter a MainWindowViewModel atual
            if (MainWindow is MainWindowViewModel mainVM)
            {
                // Limpa o pedido atual
                mainVM.LimparPedidoAtual();
                // Navega para a tela principal (menu)
                mainVM.NavegarParaMain();
            }
            else
            {
                // Alternativa: tenta obter via Application.Current
                if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainWindowVM)
                {
                    mainWindowVM.LimparPedidoAtual();
                    mainWindowVM.NavegarParaMain();
                }
                else
                {
                    // Última alternativa: cria nova instância e atualiza
                    var novaMainVM = new MainWindowViewModel();
                    novaMainVM.NavegarParaMain();
                    MainWindow.Update(novaMainVM);
                }
            }
        }

        //VALIDAÇÃO CVV 
        private bool ValidarCVV(string cvv)
        {
            return Regex.IsMatch(cvv ?? "", @"^\d{3}$");
        }

        //  Verifica se é maior que data atual
        private bool ValidarData(string data)
        {
            if (!DateTime.TryParseExact(
                data,
                "MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dt))
                return false;

            // O cartão é válido até o último dia do mês
            var ultimoDiaMes = new DateTime(dt.Year, dt.Month,
                                           DateTime.DaysInMonth(dt.Year, dt.Month));

            return ultimoDiaMes > DateTime.Now;
        }

      
        private bool ValidarCartao(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                return false;

            // Remove espaços, traços e pontos
            numero = Regex.Replace(numero, @"[\s\-\.]", "");

            // Verifica se contém apenas números
            if (!Regex.IsMatch(numero, @"^\d+$"))
                return false;

            // Verifica tamanho (13-19 dígitos para cartões válidos)
            if (numero.Length < 13 || numero.Length > 19)
                return false;

            
            int soma = 0;
            bool alternar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(numero[i].ToString());

                if (alternar)
                {
                    n *= 2;
                    if (n > 9)
                        n -= 9;
                }

                soma += n;
                alternar = !alternar;
            }

            return soma % 10 == 0;
        }

      
        private string MascararNumeroCartao(string numero)
        {
            var apenasNumeros = Regex.Replace(numero, @"[\s\-\.]", "");

            if (apenasNumeros.Length <= 4)
                return "****";

            var ultimos4 = apenasNumeros.Substring(apenasNumeros.Length - 4);
            return $"**** **** **** {ultimos4}";
        }

     
        public void FormatarNumeroCartao()
        {
            var apenasNumeros = Regex.Replace(NumeroCartao, @"[^\d]", "");

            if (apenasNumeros.Length > 0)
            {
                var formatado = "";
                for (int i = 0; i < apenasNumeros.Length; i += 4)
                {
                    if (i + 4 <= apenasNumeros.Length)
                        formatado += apenasNumeros.Substring(i, 4) + " ";
                    else
                        formatado += apenasNumeros.Substring(i);
                }

                var resultado = formatado.Trim();
                if (NumeroCartao != resultado && resultado.Length <= 19)
                    NumeroCartao = resultado;
            }
        }
    }
}