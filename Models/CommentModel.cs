using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public enum StatusKomentara
    {
        NaCekanju,
        Odobren,
        Odbijen
    }
    public class CommentModel
    {
        public int Id { get; set; }
        public string Autor { get; set; }   // korisničko ime ili "Anonimni" ako nije prijavljen
        public string Tekst { get; set; }
        public int Ocena { get; set; }      // 1–5 zvezdica

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime Datum { get; set; }

        public bool Obrisan { get; set; } = false;

        public StatusKomentara Status { get; set; } = StatusKomentara.NaCekanju;


    }
}