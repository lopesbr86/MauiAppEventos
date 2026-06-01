using System;

namespace MauiAppEventos.Models
{
    public class Evento
    {
        // Adicionamos = string.Empty; para resolver os avisos amarelos
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; } = DateTime.Now;
        public DateTime DataTermino { get; set; } = DateTime.Now.AddDays(1);
        public int NumeroParticipantes { get; set; }

        // Adicionamos = string.Empty; aqui também
        public string Local { get; set; } = string.Empty;
        public decimal CustoPorParticipante { get; set; }

        public TimeSpan Duracao => DataTermino.Date - DataInicio.Date;
        public int DuracaoEmDias => Duracao.Days;
        public decimal CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}