using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class ArrangementModel
    {
        public int Id { get; set; } // jedinstveni ID aranžmana
        public string Naziv { get; set; }
        public string Tip { get; set; } // letovanje, zimovanje, vikend, izlet
        public string Lokacija { get; set; }
        public DateTime DatumPolaska { get; set; }
        public DateTime DatumPovratka { get; set; }
        public string Prevoz { get; set; } // avion, autobus, sopstveni
        public decimal Cena { get; set; }
    }
}