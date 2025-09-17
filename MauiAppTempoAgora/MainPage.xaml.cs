using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using Microsoft.Maui.Controls;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        private readonly DataService dataService;

        public MainPage()
        {
            InitializeComponent();
            dataService = new DataService();
        }

        private async void BtnConsultar_Clicked(object sender, System.EventArgs e)
        {
            // ✅ Limpa resultado anterior
            lblResultado.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                lblResultado.Text = "⚠️ Por favor, digite o nome de uma cidade.";
                return;
            }

            // ✅ Mostra indicador de carregamento
            btnConsultar.IsEnabled = false;
            activityIndicator.IsVisible = true;

            try
            {
                // ✅ Chama o serviço com tratamento de erros
                var tempo = await dataService.GetWeatherData(txtCidade.Text);

                // ✅ Exibe TODOS os dados solicitados
                lblResultado.Text = $"🌆 Tempo em {tempo.Cidade}:\n\n" +
                                   $"🌡️ Temperatura: {tempo.Temperatura}°C\n" +
                                   $"💧 Umidade: {tempo.Umidade}%\n" +
                                   $"☁️ Condição: {tempo.Descricao}\n" +           // ✅ Descrição textual
                                   $"🌬️ Vento: {tempo.VentoVelocidade} km/h\n" +   // ✅ Velocidade do vento
                                   $"👀 Visibilidade: {tempo.Visibilidade} km";    // ✅ Visibilidade
            }
            catch (Exception ex)
            {
                // ✅ Tratamento específico de erros
                await DisplayAlert("Erro", ex.Message, "OK");
                lblResultado.Text = "❌ " + ex.Message;
            }
            finally
            {
                // ✅ Restaura interface
                btnConsultar.IsEnabled = true;
                activityIndicator.IsVisible = false;
            }
        }
    }
}