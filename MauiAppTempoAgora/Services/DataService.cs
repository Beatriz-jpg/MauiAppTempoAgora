using MauiAppTempoAgora.Models;
using System.Net;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public async Task<Tempo> GetWeatherData(string cidade)
        {
            // ✅ Verifica conexão com internet
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                throw new Exception("📡 Sem conexão com a internet. Verifique sua conexão.");
            }

            // Simula uma requisição HTTP com possíveis erros
            await Task.Delay(1500);

            // ✅ Simula cidade não encontrada
            if (cidade.ToLower() == "invalidacity")
            {
                throw new Exception("🏙️ Cidade não encontrada. Verifique o nome.");
            }

            // ✅ Simula outros erros HTTP
            if (cidade.ToLower() == "erro")
            {
                throw new Exception("❌ Erro no servidor. Tente novamente mais tarde.");
            }

            // Dados simulados de sucesso
            var random = new Random(cidade.GetHashCode());

            return new Tempo
            {
                Cidade = cidade,
                Temperatura = random.Next(15, 35),
                Umidade = random.Next(30, 90),
                Descricao = ObterDescricaoAleatoria(random),
                VentoVelocidade = random.Next(0, 20),
                Visibilidade = random.Next(5, 15)
            };
        }

        private string ObterDescricaoAleatoria(Random random)
        {
            string[] descricoes = { "Céu limpo", "Parcialmente nublado", "Nublado", "Chuva leve", "Tempestade" };
            return descricoes[random.Next(descricoes.Length)];
        }
    }
}
