using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class AccommodationUnitModel
    {
        public int Id { get; set; }                      
        public int DozvoljenBrojGostiju { get; set; }     
        public bool DozvoljeniLjubimci { get; set; }     
        public decimal Cena { get; set; }                
        public bool Rezervisana { get; set; } = false;    
        public bool Obrisan { get; set; } = false;       
        public int ArrangementId { get; set; }
        public int SmestajId { get; set; }
    }
}