using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace TuristickaAgencija.Models
    {
        public enum RezervacijaStatus
        {
            Aktivna,
            Otkazana
        }

        public class ReservationModel
        {
            public int Id { get; set; }

            public string Turista { get; set; }

            public int ArrangementId { get; set; }
            public int SmestajId { get; set; }
            public int JedinicaId { get; set; }

            public RezervacijaStatus Status { get; set; }
            public DateTime DatumRezervacije { get; set; }

            [JsonIgnore]
            public string ArrangementNaziv { get; set; }

            [JsonIgnore]
            public string SmestajNaziv { get; set; }

            [JsonIgnore]
            public string JedinicaOpis { get; set; }
       
            [JsonIgnore]
             public bool MozeOstavitiKomentar { get; set; }

    }
}

