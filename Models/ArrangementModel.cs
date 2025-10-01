using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class ArrangementModel
    {
        public int Id { get; set; }                // jedinstveni ID aranžmana
        public string Naziv { get; set; }          // naziv aranžmana
        public string Tip { get; set; }            // tip aranžmana (all inclusive, polupansion...)
        public string Prevoz { get; set; }         // tip prevoza
        public string Lokacija { get; set; }       // grad / država / regija

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumPocetka { get; set; } // datum početka putovanja

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumZavrsetka { get; set; } // datum završetka putovanja

        public int MaksimalanBrojPutnika { get; set; } // broj putnika
        public string Opis { get; set; }               // opis aranžmana
        public string Program { get; set; }            // program putovanja
        public string Poster { get; set; }             // URL ili naziv slike postera

        public List<AccommodationModel> Smestaji { get; set; } = new List<AccommodationModel>();
        public bool Obrisan { get; set; } = false;

        public string Kreirao { get; set; }


    }
}