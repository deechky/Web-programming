using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class AccommodationModel
    {
        public int Id { get; set; }                         // jedinstveni ID smeštaja
        public string Tip { get; set; }                     // hotel, motel, vila
        public string Naziv { get; set; }                   // naziv smeštaja
        public int BrojZvezdica { get; set; }               // broj zvezdica
        public bool Bazen { get; set; }                     // postojanje bazena
        public bool SpaCentar { get; set; }                 // postojanje spa centra
        public bool InvaliditetPrilagodjeno { get; set; }   // prilagođeno osobama sa invaliditetom
        public bool Wifi { get; set; }                      // postoji wifi

        public List<AccommodationUnitModel> Jedinice { get; set; } // lista jedinica

        public bool Obrisan { get; set; } = false;          // logičko brisanje

        public AccommodationModel()
        {
            Jedinice = new List<AccommodationUnitModel>();
        }

        public List<CommentModel> Komentari { get; set; } = new List<CommentModel>();

    }
}