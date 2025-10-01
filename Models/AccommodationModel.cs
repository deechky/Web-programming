using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TuristickaAgencija.Models
{
    public class AccommodationModel
    {
        public int Id { get; set; }                        
        public string Tip { get; set; }                    
        public string Naziv { get; set; }                   
        public int BrojZvezdica { get; set; }               
        public bool Bazen { get; set; }                     
        public bool SpaCentar { get; set; }                 
        public bool InvaliditetPrilagodjeno { get; set; }   
        public bool Wifi { get; set; }                      

        public List<AccommodationUnitModel> Jedinice { get; set; } 

        public bool Obrisan { get; set; } = false;         

        public AccommodationModel()
        {
            Jedinice = new List<AccommodationUnitModel>();
        }

        public List<CommentModel> Komentari { get; set; } = new List<CommentModel>();

    }
}