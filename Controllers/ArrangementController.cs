using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class ArrangementController : Controller
    {
        private string putovanjaPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/putovanja.json");
        private string rezervacijePath = System.Web.HttpContext.Current.Server.MapPath("~/Data/reservations.json");

        private List<ArrangementModel> UcitajPutovanja()
        {
            if (!System.IO.File.Exists(putovanjaPath))
                return new List<ArrangementModel>();

            var json = System.IO.File.ReadAllText(putovanjaPath);
            var settings = new JsonSerializerSettings { DateFormatString = "dd/MM/yyyy" };
            return JsonConvert.DeserializeObject<List<ArrangementModel>>(json, settings);
        }

        private void SacuvajPutovanja(List<ArrangementModel> putovanja)
        {
            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));
        }

        private List<ReservationModel> UcitajRezervacije()
        {
            if (!System.IO.File.Exists(rezervacijePath))
                return new List<ReservationModel>();
            return JsonConvert.DeserializeObject<List<ReservationModel>>(System.IO.File.ReadAllText(rezervacijePath));
        }

        // ================== LISTA ==================
        public ActionResult Lista(string search, string sort, string tipAranzmana, string prevoz,
            DateTime? pocetakOd, DateTime? pocetakDo, DateTime? krajOd, DateTime? krajDo)
        {
            var putovanja = UcitajPutovanja().Where(p => !p.Obrisan).ToList();

            if (!string.IsNullOrEmpty(search))
                putovanja = putovanja.Where(p => p.Naziv != null && p.Naziv.ToLower().Contains(search.ToLower())).ToList();

            if (!string.IsNullOrEmpty(tipAranzmana))
                putovanja = putovanja.Where(p => p.Tip != null && p.Tip.Equals(tipAranzmana, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(prevoz))
                putovanja = putovanja.Where(p => p.Prevoz != null && p.Prevoz.Equals(prevoz, StringComparison.OrdinalIgnoreCase)).ToList();

            if (pocetakOd.HasValue) putovanja = putovanja.Where(p => p.DatumPocetka >= pocetakOd.Value).ToList();
            if (pocetakDo.HasValue) putovanja = putovanja.Where(p => p.DatumPocetka <= pocetakDo.Value).ToList();
            if (krajOd.HasValue) putovanja = putovanja.Where(p => p.DatumZavrsetka >= krajOd.Value).ToList();
            if (krajDo.HasValue) putovanja = putovanja.Where(p => p.DatumZavrsetka <= krajDo.Value).ToList();

            switch (sort)
            {
                case "naziv_asc": putovanja = putovanja.OrderBy(p => p.Naziv).ToList(); break;
                case "naziv_desc": putovanja = putovanja.OrderByDescending(p => p.Naziv).ToList(); break;
                case "pocetak_asc": putovanja = putovanja.OrderBy(p => p.DatumPocetka).ToList(); break;
                case "pocetak_desc": putovanja = putovanja.OrderByDescending(p => p.DatumPocetka).ToList(); break;
                case "kraj_asc": putovanja = putovanja.OrderBy(p => p.DatumZavrsetka).ToList(); break;
                case "kraj_desc": putovanja = putovanja.OrderByDescending(p => p.DatumZavrsetka).ToList(); break;
                default: putovanja = putovanja.OrderBy(p => p.DatumPocetka).ToList(); break;
            }

            return View("Lista", putovanja);
        }

        // ================== DETALJI ==================
        public ActionResult Detalji(int? id, string naziv, string tip, string zvezdice,
            string bazen, string spa, string invaliditet, string wifi,
            int? minGostiju, int? maxGostiju, string ljubimci,
            string sortSmestaji, string sortJedinice, int? smestajId)
        {
            if (!id.HasValue) return RedirectToAction("Lista");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == id.Value);
            if (aranzman == null) return HttpNotFound();

            var smestaji = aranzman.Smestaji?.Where(s => !s.Obrisan).ToList() ?? new List<AccommodationModel>();

            if (!string.IsNullOrEmpty(naziv))
                smestaji = smestaji.Where(s => s.Naziv.ToLower().Contains(naziv.ToLower())).ToList();
            if (!string.IsNullOrEmpty(tip))
                smestaji = smestaji.Where(s => s.Tip.ToLower().Contains(tip.ToLower())).ToList();
            if (!string.IsNullOrEmpty(zvezdice) && int.TryParse(zvezdice, out int zv))
                smestaji = smestaji.Where(s => s.BrojZvezdica == zv).ToList();
            if (bazen == "true") smestaji = smestaji.Where(s => s.Bazen).ToList();
            if (spa == "true") smestaji = smestaji.Where(s => s.SpaCentar).ToList();
            if (invaliditet == "true") smestaji = smestaji.Where(s => s.InvaliditetPrilagodjeno).ToList();
            if (wifi == "true") smestaji = smestaji.Where(s => s.Wifi).ToList();

            switch (sortSmestaji)
            {
                case "naziv_asc": smestaji = smestaji.OrderBy(s => s.Naziv).ToList(); break;
                case "naziv_desc": smestaji = smestaji.OrderByDescending(s => s.Naziv).ToList(); break;
                case "jedinice_asc": smestaji = smestaji.OrderBy(s => s.Jedinice?.Count ?? 0).ToList(); break;
                case "jedinice_desc": smestaji = smestaji.OrderByDescending(s => s.Jedinice?.Count ?? 0).ToList(); break;
                case "slobodne_asc": smestaji = smestaji.OrderBy(s => s.Jedinice?.Count(j => !j.Obrisan && !j.Rezervisana) ?? 0).ToList(); break;
                case "slobodne_desc": smestaji = smestaji.OrderByDescending(s => s.Jedinice?.Count(j => !j.Obrisan && !j.Rezervisana) ?? 0).ToList(); break;
            }
            aranzman.Smestaji = smestaji;

            if (smestajId.HasValue)
            {
                var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId.Value);
                if (smestaj != null && smestaj.Jedinice != null)
                {
                    var jedinice = smestaj.Jedinice.Where(j => !j.Obrisan).ToList();
                    if (minGostiju.HasValue) jedinice = jedinice.Where(j => j.DozvoljenBrojGostiju >= minGostiju.Value).ToList();
                    if (maxGostiju.HasValue) jedinice = jedinice.Where(j => j.DozvoljenBrojGostiju <= maxGostiju.Value).ToList();
                    if (ljubimci == "true") jedinice = jedinice.Where(j => j.DozvoljeniLjubimci).ToList();

                    switch (sortJedinice)
                    {
                        case "gostiju_asc": jedinice = jedinice.OrderBy(j => j.DozvoljenBrojGostiju).ToList(); break;
                        case "gostiju_desc": jedinice = jedinice.OrderByDescending(j => j.DozvoljenBrojGostiju).ToList(); break;
                        case "cena_asc": jedinice = jedinice.OrderBy(j => j.Cena).ToList(); break;
                        case "cena_desc": jedinice = jedinice.OrderByDescending(j => j.Cena).ToList(); break;
                    }

                    smestaj.Jedinice = jedinice;
                }
            }

            return View("Detalji", aranzman);
        }

        // ============== DODAJ / IZMENI / OBRISI ARANŽMAN ==============
        public ActionResult Dodaj()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");
            return View("Dodaj");
        }

        [HttpPost]
        public ActionResult Dodaj(ArrangementModel novi)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            novi.Id = putovanja.Any() ? putovanja.Max(p => p.Id) + 1 : 1;
            novi.Kreirao = user.KorisnickoIme;
            putovanja.Add(novi);
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }

        public ActionResult Izmeni(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);
            if (aranzman == null) return HttpNotFound();

            return View("Izmeni", aranzman);
        }

        [HttpPost]
        public ActionResult Izmeni(ArrangementModel izmenjen)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var index = putovanja.FindIndex(p => p.Id == izmenjen.Id);
            if (index == -1) return HttpNotFound();

            izmenjen.Kreirao = putovanja[index].Kreirao; // ne gubi menadžera
            putovanja[index] = izmenjen;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }

        public ActionResult Obrisi(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer) return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);
            if (aranzman == null) return HttpNotFound();

            return View("Obrisi", aranzman);
        }

        [HttpPost, ActionName("Obrisi")]
        public ActionResult ObrisiPotvrda(int id)
        {
            var rezervacije = UcitajRezervacije();
            if (rezervacije.Any(r => r.ArrangementId == id && r.Status == RezervacijaStatus.Aktivna))
            {
                TempData["Error"] = "Ne možete obrisati aranžman jer postoje rezervacije.";
                return RedirectToAction("Lista");
            }

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);
            if (aranzman == null) return HttpNotFound();

            aranzman.Obrisan = true;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }
        // ============== SMESTAJ (Dodaj/Izmeni/Obrisi) ==============
        public ActionResult DodajSmestaj(int arrangementId)
        {
            ViewBag.ArrangementId = arrangementId;
            return View("DodajSmestaj");
        }

        [HttpPost]
        public ActionResult DodajSmestaj(int arrangementId, AccommodationModel novi)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            novi.Id = aranzman.Smestaji.Any() ? aranzman.Smestaji.Max(s => s.Id) + 1 : 1;
            aranzman.Smestaji.Add(novi);

            SacuvajPutovanja(putovanja);
            TempData["Success"] = "✅ Smeštaj je uspešno dodat.";

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        public ActionResult IzmeniSmestaj(int arrangementId, int smestajId)
        {
            var aranzman = UcitajPutovanja().FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            return View("IzmeniSmestaj", smestaj);
        }

        [HttpPost]
        public ActionResult IzmeniSmestaj(int arrangementId, AccommodationModel izmenjen)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var index = aranzman.Smestaji.FindIndex(s => s.Id == izmenjen.Id);
            if (index == -1) return HttpNotFound();

            aranzman.Smestaji[index] = izmenjen;

            SacuvajPutovanja(putovanja);
            TempData["Success"] = "✅ Smeštaj je uspešno izmenjen.";

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        public ActionResult ObrisiSmestaj(int arrangementId, int smestajId)
        {
            var aranzman = UcitajPutovanja().FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;   

            return View("ObrisiSmestaj", smestaj);
        }

        [HttpPost, ActionName("ObrisiSmestaj")]
        public ActionResult ObrisiSmestajPotvrda(int arrangementId, int smestajId)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            if (aranzman.DatumPocetka > DateTime.Now)
            {
                TempData["Error"] = "❌ Ne možete obrisati smeštaj jer postoji budući aranžman.";
                return RedirectToAction("Detalji", new { id = arrangementId });
            }

            smestaj.Obrisan = true;
            SacuvajPutovanja(putovanja);

            TempData["Success"] = "✅ Smeštaj je uspešno obrisan.";
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // ============== JEDINICE (Dodaj/Izmeni/Obrisi) ==============
        public ActionResult DodajJedinicu(int arrangementId, int smestajId)
        {
            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View("DodajJedinicu", new AccommodationUnitModel());
        }

        [HttpPost]
        public ActionResult DodajJedinicu(int arrangementId, int smestajId, AccommodationUnitModel nova)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);

            if (smestaj == null) return HttpNotFound();
            if (smestaj.Jedinice == null) smestaj.Jedinice = new List<AccommodationUnitModel>();

            nova.Id = smestaj.Jedinice.Any() ? smestaj.Jedinice.Max(j => j.Id) + 1 : 1;
            smestaj.Jedinice.Add(nova);

            SacuvajPutovanja(putovanja);
            TempData["Success"] = "✅ Jedinica je uspešno dodata.";

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        public ActionResult IzmeniJedinicu(int arrangementId, int smestajId, int jedinicaId)
        {
            var aranzman = UcitajPutovanja().FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View("IzmeniJedinicu", jedinica);
        }

        [HttpPost]
        public ActionResult IzmeniJedinicu(int arrangementId, int smestajId, AccommodationUnitModel izmenjena)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var index = smestaj?.Jedinice.FindIndex(j => j.Id == izmenjena.Id) ?? -1;

            if (index == -1) return HttpNotFound();

            if (smestaj.Jedinice[index].Rezervisana && aranzman.DatumPocetka > DateTime.Now)
            {
                TempData["Error"] = "❌ Ne možete menjati ovu jedinicu jer ima aktivnu rezervaciju.";
                return RedirectToAction("Detalji", new { id = arrangementId });
            }

            smestaj.Jedinice[index] = izmenjena;
            SacuvajPutovanja(putovanja);

            TempData["Success"] = "✅ Jedinica je uspešno izmenjena.";
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        public ActionResult ObrisiJedinicu(int arrangementId, int smestajId, int jedinicaId)
        {
            var aranzman = UcitajPutovanja().FirstOrDefault(a => a.Id == arrangementId);
            var smestaj = aranzman?.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var jedinica = smestaj?.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View("ObrisiJedinicu", jedinica);
        }

        [HttpPost, ActionName("ObrisiJedinicu")]
        public ActionResult ObrisiJedinicuPotvrda(int arrangementId, int smestajId, int jedinicaId)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            var jedinica = smestaj.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica == null) return HttpNotFound();

            if (jedinica.Rezervisana && aranzman.DatumPocetka > DateTime.Now)
            {
                TempData["Error"] = "❌ Nije moguće obrisati jedinicu jer je rezervisana.";
                return RedirectToAction("Detalji", new { id = arrangementId });
            }

            jedinica.Obrisan = true;
            SacuvajPutovanja(putovanja);

            TempData["Success"] = "✅ Jedinica je uspešno obrisana.";
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // ============== KOMENTARI ==============
        public ActionResult Komentari()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja()
                .Where(a => a.Kreirao == user.KorisnickoIme) // samo aranžmani tog menadžera
                .ToList();

            var komentari = new List<(ArrangementModel, AccommodationModel, CommentModel)>();

            foreach (var aranzman in putovanja)
            {
                foreach (var smestaj in aranzman.Smestaji)
                {
                    if (smestaj.Komentari == null) continue;
                    foreach (var kom in smestaj.Komentari)
                        komentari.Add((aranzman, smestaj, kom));
                }
            }

            return View("Komentari", komentari);
        }

        public ActionResult OdobriKomentar(int arrangementId, int smestajId, int komentarId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null || aranzman.Kreirao != user.KorisnickoIme) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var komentar = smestaj?.Komentari.FirstOrDefault(k => k.Id == komentarId);
            if (komentar == null) return HttpNotFound();

            komentar.Status = StatusKomentara.Odobren;
            SacuvajPutovanja(putovanja);

            TempData["Success"] = "✅ Komentar je odobren.";
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        public ActionResult OdbijKomentar(int arrangementId, int smestajId, int komentarId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null || aranzman.Kreirao != user.KorisnickoIme) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            var komentar = smestaj?.Komentari.FirstOrDefault(k => k.Id == komentarId);
            if (komentar == null) return HttpNotFound();

            komentar.Status = StatusKomentara.Odbijen;
            SacuvajPutovanja(putovanja);

            TempData["Error"] = "❌ Komentar je odbijen.";
            return RedirectToAction("Detalji", new { id = arrangementId });
        }


    }
}
