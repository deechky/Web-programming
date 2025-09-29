using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class ReservationController : Controller
    {
        private string rezervacijePath = System.Web.HttpContext.Current.Server.MapPath("~/Data/reservations.json");
        private string putovanjaPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/putovanja.json");

        private List<ReservationModel> UcitajRezervacije()
        {
            if (!System.IO.File.Exists(rezervacijePath))
                return new List<ReservationModel>();

            var json = System.IO.File.ReadAllText(rezervacijePath);
            return JsonConvert.DeserializeObject<List<ReservationModel>>(json);
        }

        private void SacuvajRezervacije(List<ReservationModel> rezervacije)
        {
            System.IO.File.WriteAllText(rezervacijePath, JsonConvert.SerializeObject(rezervacije, Formatting.Indented));
        }

        // ================= TURISTA =================

        public ActionResult MojeRezervacije()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije().Where(x => x.Turista == user.KorisnickoIme).ToList();
            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));

            // Dopuni rezervacije nazivima
            foreach (var r in rezervacije)
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == r.SmestajId);
                var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == r.JedinicaId);

                r.ArrangementNaziv = aranzman?.Naziv;
                r.SmestajNaziv = smestaj?.Naziv;
                r.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";
            }

            return View("MojeRezervacije",
    rezervacije.Where(x => x.Turista == user.KorisnickoIme && x.Status == RezervacijaStatus.Aktivna).ToList());

        }

        public ActionResult Rezervisi(int arrangementId, int smestajId, int jedinicaId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();

            var nova = new ReservationModel
            {
                Id = rezervacije.Any() ? rezervacije.Max(r => r.Id) + 1 : 1,
                Turista = user.KorisnickoIme,
                ArrangementId = arrangementId,
                SmestajId = smestajId,
                JedinicaId = jedinicaId,
                Status = RezervacijaStatus.Aktivna,
                DatumRezervacije = DateTime.Now
            };

            rezervacije.Add(nova);
            SacuvajRezervacije(rezervacije);

            // Obeleži jedinicu kao zauzetu
            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));

            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);

            if (jedinica != null)
                jedinica.Rezervisana = true;

            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            return RedirectToAction("Detalji", "Arrangement", new { id = arrangementId });
        }

        public ActionResult Otkazi(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var rez = rezervacije.FirstOrDefault(r => r.Id == id && r.Turista == user.KorisnickoIme);
            if (rez == null) return HttpNotFound();

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == rez.ArrangementId);
            if (aranzman == null) return HttpNotFound();

            // zabrani otkazivanje ako je aranžman završen
            if (aranzman.DatumZavrsetka < DateTime.Now)
            {
                TempData["Error"] = "Ne možete otkazati rezervaciju jer je aranžman već završen.";
                return RedirectToAction("MojeRezervacije");
            }

            rez.Status = RezervacijaStatus.Otkazana;

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == rez.SmestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == rez.JedinicaId);
            if (jedinica != null)
                jedinica.Rezervisana = false;

            SacuvajRezervacije(rezervacije);
            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            return RedirectToAction("MojeRezervacije");
        }

        // ================= MENADŽER =================

        public ActionResult Lista()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(
                System.IO.File.ReadAllText(putovanjaPath)
            );

            foreach (var r in rezervacije)
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == r.SmestajId);
                var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == r.JedinicaId);

                r.ArrangementNaziv = aranzman?.Naziv;
                r.SmestajNaziv = smestaj?.Naziv;
                r.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";
            }

            return View("Lista", rezervacije);
        }

    }
}
