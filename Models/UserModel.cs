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

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime DatumRodjenja { get; set; }

        public Uloga Uloga { get; set; }

        public List<ArrangementModel> KreiraniAranzmani { get; set; }

        public UserModel()
        {
            KreiraniAranzmani = new List<ArrangementModel>();
        }
    }
}
