using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class AccommodationUnitModel
    {
        public int Id { get; set; }                       // jedinstveni ID smeštajne jedinice
        public int DozvoljenBrojGostiju { get; set; }     // dozvoljen broj gostiju
        public bool DozvoljeniLjubimci { get; set; }      // da/ne
        public decimal Cena { get; set; }                 // cena za celu jedinicu
        public bool Rezervisana { get; set; } = false;    // da/ne (slobodna ili zauzeta)
        public bool Obrisan { get; set; } = false;        // logičko brisanje
        public int ArrangementId { get; set; }
        public int SmestajId { get; set; }
    }
}