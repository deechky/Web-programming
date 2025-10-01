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

        // ================== TURISTA ==================
        public ActionResult MojeRezervacije(string naziv, string status, int? id, string sort)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije().Where(x => x.Turista == user.KorisnickoIme).ToList();
            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));

            foreach (var r in rezervacije)
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == r.SmestajId);
                var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == r.JedinicaId);

                r.ArrangementNaziv = aranzman?.Naziv;
                r.SmestajNaziv = smestaj?.Naziv;
                r.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";

                // Može komentar samo ako je rezervacija bila aktivna i aranžman završen
                if (aranzman != null)
                {
                    r.MozeOstavitiKomentar = r.Status == RezervacijaStatus.Aktivna &&
                                             aranzman.DatumZavrsetka < DateTime.Now;
                }
            }

            if (!string.IsNullOrEmpty(naziv))
                rezervacije = rezervacije.Where(r => r.ArrangementNaziv != null &&
                                                     r.ArrangementNaziv.ToLower().Contains(naziv.ToLower())).ToList();

            if (!string.IsNullOrEmpty(status))
                rezervacije = rezervacije.Where(r => r.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();

            if (id.HasValue)
                rezervacije = rezervacije.Where(r => r.Id == id.Value).ToList();

            switch (sort)
            {
                case "naziv_asc": rezervacije = rezervacije.OrderBy(r => r.ArrangementNaziv).ToList(); break;
                case "naziv_desc": rezervacije = rezervacije.OrderByDescending(r => r.ArrangementNaziv).ToList(); break;
            }

            var aktivne = new List<ReservationModel>();
            var istorija = new List<ReservationModel>();

            foreach (var r in rezervacije)
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                if (aranzman == null) continue;

                if (r.Status == RezervacijaStatus.Aktivna && aranzman.DatumZavrsetka > DateTime.Now)
                    aktivne.Add(r);
                else
                    istorija.Add(r);
            }

            ViewBag.Aktivne = aktivne;
            ViewBag.Istorija = istorija;

            return View("MojeRezervacije", rezervacije);
        }

        public ActionResult Rezervisi(int arrangementId, int smestajId, int jedinicaId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();

            // sprečava duplu aktivnu rezervaciju iste jedinice
            if (rezervacije.Any(r => r.Turista == user.KorisnickoIme &&
                                     r.ArrangementId == arrangementId &&
                                     r.SmestajId == smestajId &&
                                     r.JedinicaId == jedinicaId &&
                                     r.Status == RezervacijaStatus.Aktivna))
            {
                TempData["Error"] = "Već imate aktivnu rezervaciju za ovu jedinicu.";
                return RedirectToAction("Detalji", "Arrangement", new { id = arrangementId });
            }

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

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica != null) jedinica.Rezervisana = true;

            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            TempData["Success"] = "Uspešno ste rezervisali jedinicu.";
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

            if (aranzman.DatumZavrsetka < DateTime.Now)
            {
                TempData["Error"] = "Ne možete otkazati rezervaciju jer je aranžman već završen.";
                return RedirectToAction("MojeRezervacije");
            }

            rez.Status = RezervacijaStatus.Otkazana;
            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == rez.SmestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == rez.JedinicaId);
            if (jedinica != null) jedinica.Rezervisana = false;

            SacuvajRezervacije(rezervacije);
            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            TempData["Success"] = "Uspešno ste otkazali rezervaciju.";
            return RedirectToAction("MojeRezervacije");
        }

        // ================== KOMENTARI ==================
        [HttpGet]
        public ActionResult OstaviKomentar(int rezervacijaId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista) return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var rez = rezervacije.FirstOrDefault(r => r.Id == rezervacijaId && r.Turista == user.KorisnickoIme);
            if (rez == null) return HttpNotFound();

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == rez.ArrangementId);
            if (aranzman == null || aranzman.DatumZavrsetka > DateTime.Now) return HttpNotFound();

            ViewBag.AranzmanNaziv = aranzman.Naziv;
            return View("OstaviKomentar", new LeaveCommentViewModel { RezervacijaId = rezervacijaId });
        }

        [HttpPost]
        public ActionResult OstaviKomentar(LeaveCommentViewModel model)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista) return RedirectToAction("Login", "Auth");
            if (!ModelState.IsValid) return View(model);

            var rezervacije = UcitajRezervacije();
            var rez = rezervacije.FirstOrDefault(r => r.Id == model.RezervacijaId && r.Turista == user.KorisnickoIme);
            if (rez == null) return HttpNotFound();

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == rez.ArrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == rez.SmestajId);
            if (smestaj == null) return HttpNotFound();

            if (smestaj.Komentari == null)
                smestaj.Komentari = new List<CommentModel>();

            smestaj.Komentari.Add(new CommentModel
            {
                Id = smestaj.Komentari.Any() ? smestaj.Komentari.Max(c => c.Id) + 1 : 1,
                Autor = user.KorisnickoIme,
                Datum = DateTime.Now,
                Tekst = model.Tekst,
                Ocena = model.Ocena,
                Obrisan = false,
                Status = StatusKomentara.NaCekanju
            });

            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));
            TempData["Success"] = "Uspešno ste ostavili komentar.";
            return RedirectToAction("MojeRezervacije");
        }

        // ================== MENADŽER ==================
        public ActionResult Lista()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));

            // filtriraj samo rezervacije aranžmana koje je kreirao ovaj menadžer
            var mojeRezervacije = rezervacije.Where(r =>
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                return aranzman != null && aranzman.Kreirao == user.KorisnickoIme;
            }).ToList();

            foreach (var r in mojeRezervacije)
            {
                var aranzman = putovanja.FirstOrDefault(a => a.Id == r.ArrangementId);
                var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == r.SmestajId);
                var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == r.JedinicaId);

                r.ArrangementNaziv = aranzman?.Naziv;
                r.SmestajNaziv = smestaj?.Naziv;
                r.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";

                r.MozeOstavitiKomentar = aranzman != null &&
                                         aranzman.DatumZavrsetka < DateTime.Now &&
                                         r.Status == RezervacijaStatus.Aktivna;
            }

            return View("Lista", mojeRezervacije);
        }

        public ActionResult Detalji(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Turista) return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var rez = rezervacije.FirstOrDefault(r => r.Id == id && r.Turista == user.KorisnickoIme);
            if (rez == null) return HttpNotFound();

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == rez.ArrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == rez.SmestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == rez.JedinicaId);

            rez.ArrangementNaziv = aranzman?.Naziv;
            rez.SmestajNaziv = smestaj?.Naziv;
            rez.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";

            ViewBag.Aranzman = aranzman;
            ViewBag.Smestaj = smestaj;
            ViewBag.Jedinica = jedinica;

            return View("Detalji", rez);
        }
        public ActionResult DetaljiMenadzer(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var rezervacije = UcitajRezervacije();
            var rez = rezervacije.FirstOrDefault(r => r.Id == id);
            if (rez == null) return HttpNotFound();

            var putovanja = JsonConvert.DeserializeObject<List<ArrangementModel>>(System.IO.File.ReadAllText(putovanjaPath));
            var aranzman = putovanja.FirstOrDefault(a => a.Id == rez.ArrangementId);

            // ✅ menadžer može gledati samo svoje aranžmane
            if (aranzman == null || aranzman.Kreirao != user.KorisnickoIme)
                return new HttpUnauthorizedResult();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == rez.SmestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == rez.JedinicaId);

            rez.ArrangementNaziv = aranzman?.Naziv;
            rez.SmestajNaziv = smestaj?.Naziv;
            rez.JedinicaOpis = jedinica != null ? $"{jedinica.DozvoljenBrojGostiju} gostiju - {jedinica.Cena}€" : "";

            ViewBag.Aranzman = aranzman;
            ViewBag.Smestaj = smestaj;
            ViewBag.Jedinica = jedinica;

            return View("DetaljiMenadzer", rez);
        }

    }
}
