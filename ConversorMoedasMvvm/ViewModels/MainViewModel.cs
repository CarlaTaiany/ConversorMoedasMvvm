using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConversorMoedasMvvm.ViewModels
{    //Inicialize os valores padrão para as propriedades do ViewModel aqui
    public class MainViewModel : INotifyPropertyChanged
    {
        public void InitDefaults()
        {
            //Seleciona o menu de origem como BRL e o de destino como USD
            FromPicker.SelectedIndex = IndexOf(FromPicker, "BRL");
            ToPicker.SelectedIndex = IndexOf(ToPicker, "USD");

            //Mensagem informativa sobre os valores fictícios
            InfoLabel.Text = "Valores fictícios.";
            //Limpa o resultado da conversão
            Result.Text = string.Empty;
        }

        //Retorna o índice do item no Picker
        int IndexOf(Picker picker, string item) => picker.Items.IndexOf(item);

        //Troca as moedas selecionadas entre si
        public void OnInverterClicked(object sender, EventArgs e)
        {
            var fromIndex = FromPicker.SelectedIndex;
            FromPicker.SelectedIndex = ToPicker.SelectedIndex;
            ToPicker.SelectedIndex = fromIndex;

        }

        //Quando o usuário muda a moeda, limpa o resultado da conversão
        public void OnPickerChanged(object sender, EventArgs e)
        {
            //InfoRateHint(); // Comentado
            ResultLabel.Text = string.Empty;
        }

        // Quando o valor digitado muda
        void OnAmountChanged(object sender, TextChangedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(AmountEntry.Text))
            {
                InfoLabel.Text = "Digite um valor para converter."; // Mostra aviso se campo estiver vazio
            }
            else
            {
                //InfoRateHint(); // Comentado
            }
        }

        // Mostra uma dica com a taxa de conversão entre as moedas selecionadas
        void InfoRateHint()
        {
            var from = GetFrom();
            var to = GetTo();

            if (from is null || to is null) return;

            if (from == null)
            {
                InfoLabel.Text = "Mesma moeda selecionada";
            }
            else
            {
                var rate = Rate(from, to);
                InfoLabel.Text = $"1 {from} = {rate:0.####} {to}"; // Exibe a taxa no formato: 1 BRL = X USD
            }
        }

        // Evento do botão de conversão
        async void OnConvertClicked(object sender, EventArgs e)
        {
            try
            {
                var from = GetFrom();
                var to = GetTo();

                // Verifica se o campo está vazio
                if (string.IsNullOrWhiteSpace(AmountEntry.Text))
                {
                    await DisplayAlert("Atencao", "informe o valor numerico um ", "OK");
                    return;
                }

                // Tenta converter o texto digitado para número
                if (!decimal.TryParse(AmountEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount < 0)
                {
                    await DisplayAlert("Atencao", "valor invalido", "OK");
                    return;
                }

                // Faz a conversão entre moedas
                var result = Convert(from, to, amount);

                // Pega a cultura da moeda de destino para formatar
                var culture = new CultureInfo(_cultureByCurrency[to]);

                // Formata o resultado no estilo da moeda de destino
                var formated = result.ToString("C", culture);

                // Exibe o resultado no formato: 100 BRL = $XX.XX
                ResultLabel.Text = $"{amount} {from} = {formated}";

                // Atualiza a taxa mostrada abaixo
                InfoRateHint();
            }
            catch (Exception ex)
            {
                await DisplayAlert("erro", "falha ao converter", "OK"); // Mensagem de erro genérica
            }
        }

    }
}
