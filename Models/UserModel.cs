using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace TuristickaAgencija.Models
{
    public enum Uloga
    {
        Admin,
        Menadzer,
        Turista
    }

    public enum Pol
    {
        Muski,
        Zenski
    }

    public class UserModel
    {
        public string KorisnickoIme { get; set; }
        public string Lozinka { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public Pol Pol { get; set; }
        public string Email { get; set; }

        // Samo DateTime, format će se rešavati prilikom serijalizacije/deserijalizacije
        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumRodjenja { get; set; }

        public Uloga Uloga { get; set; }

        // Za turiste će biti prazno, za menadžere popunjeno
        public List<ArrangementModel> KreiraniAranzmani { get; set; }

        // 🔹 KONSTRUKTOR da inicijalizuje liste
        public UserModel()
        {
            KreiraniAranzmani = new List<ArrangementModel>();
        }
    }
}
