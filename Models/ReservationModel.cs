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

            // Turista koji pravi rezervaciju
            public string Turista { get; set; }

            // Veze ka aranžmanu/smeštaju/jedinici
            public int ArrangementId { get; set; }
            public int SmestajId { get; set; }
            public int JedinicaId { get; set; }

            // Status i datum
            public RezervacijaStatus Status { get; set; }
            public DateTime DatumRezervacije { get; set; }

            // 👇 Ova polja NEĆE ići u JSON fajl (koristimo ih samo za prikaz u view-u)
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

