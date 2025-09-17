namespace MauiAppTempoAgora.Models
{
    public class Tempo
    {
        public string Cidade { get; set; } = string.Empty;
        public double Temperatura { get; set; }
        public int Umidade { get; set; }
        public string Descricao { get; set; } = string.Empty;    // ✅ Descrição textual
        public double VentoVelocidade { get; set; }             // ✅ Velocidade do vento
        public int Visibilidade { get; set; }                   // ✅ Visibilidade
    }
}