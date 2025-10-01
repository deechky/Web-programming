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
        public int Id { get; set; }               
        public string Naziv { get; set; }          
        public string Tip { get; set; }           
        public string Prevoz { get; set; }       
        public string Lokacija { get; set; }      

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumPocetka { get; set; } 

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumZavrsetka { get; set; } 

        public int MaksimalanBrojPutnika { get; set; } 
        public string Opis { get; set; }              
        public string Program { get; set; }           
        public string Poster { get; set; }            

        public List<AccommodationModel> Smestaji { get; set; } = new List<AccommodationModel>();
        public bool Obrisan { get; set; } = false;

        public string Kreirao { get; set; }


    }
}