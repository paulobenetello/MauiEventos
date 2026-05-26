using System;
using System.Collections.Generic;
using System.Text;

namespace MauiEventos.Models
{
    public class Evento
    {
        public string NmEvento { get; set; }
        public DateTime DtInicio { get; set; }
        public DateTime DtTermino { get; set; }
        public Locais LcEvento { get; set; }
        public double QtdParticipantes { get; set; }
        public double CtParticipante { get; set; }
        public TimeSpan Duracao
        {
            get => (DtTermino - DtInicio);
        }
        public double CustoParticipantes
        {
            get => QtdParticipantes * CtParticipante;
        }
        public double CustoDias
        {
            get => Duracao.Days * 100;
        }
        public double CustoTotal
        {
            get => CustoDias + CustoParticipantes + LcEvento.PrecoLocal;
        }
    }
    
}
