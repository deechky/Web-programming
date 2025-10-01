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

        private List<ArrangementModel> UcitajPutovanja()
        {
            if (!System.IO.File.Exists(putovanjaPath))
                return new List<ArrangementModel>();

            var json = System.IO.File.ReadAllText(putovanjaPath);

            var settings = new JsonSerializerSettings
            {
                DateFormatString = "dd/MM/yyyy"
            };

            return JsonConvert.DeserializeObject<List<ArrangementModel>>(json, settings);
        }

        private void SacuvajPutovanja(List<ArrangementModel> putovanja)
        {
            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));
        }

        // ================== ARANŽMANI ==================

        // ================== ARANŽMANI ==================

        public ActionResult Lista(
    string search,
    string sort,
    string tipAranzmana,
    string prevoz,
    DateTime? pocetakOd,
    DateTime? pocetakDo,
    DateTime? krajOd,
    DateTime? krajDo
)
        {
            var putovanja = UcitajPutovanja().Where(p => !p.Obrisan).ToList();

            // --- Globalna pretraga po nazivu (ako je unet tekst) ---
            if (!string.IsNullOrEmpty(search))
            {
                string s = search.ToLower();
                putovanja = putovanja.Where(p =>
                    (p.Naziv != null && p.Naziv.ToLower().Contains(s))
                ).ToList();
            }

            // --- Filter: Tip aranžmana ---
            if (!string.IsNullOrEmpty(tipAranzmana))
                putovanja = putovanja.Where(p => p.Tip != null && p.Tip.Equals(tipAranzmana, StringComparison.OrdinalIgnoreCase)).ToList();

            // --- Filter: Tip prevoza ---
            if (!string.IsNullOrEmpty(prevoz))
                putovanja = putovanja.Where(p => p.Prevoz != null && p.Prevoz.Equals(prevoz, StringComparison.OrdinalIgnoreCase)).ToList();

            // --- Filter: Datum početka ---
            if (pocetakOd.HasValue)
                putovanja = putovanja.Where(p => p.DatumPocetka >= pocetakOd.Value).ToList();

            if (pocetakDo.HasValue)
                putovanja = putovanja.Where(p => p.DatumPocetka <= pocetakDo.Value).ToList();

            // --- Filter: Datum završetka ---
            if (krajOd.HasValue)
                putovanja = putovanja.Where(p => p.DatumZavrsetka >= krajOd.Value).ToList();

            if (krajDo.HasValue)
                putovanja = putovanja.Where(p => p.DatumZavrsetka <= krajDo.Value).ToList();

            // --- Sortiranje ---
            switch (sort)
            {
                case "naziv_asc":
                    putovanja = putovanja.OrderBy(p => p.Naziv).ToList();
                    break;
                case "naziv_desc":
                    putovanja = putovanja.OrderByDescending(p => p.Naziv).ToList();
                    break;
                case "pocetak_asc":
                    putovanja = putovanja.OrderBy(p => p.DatumPocetka).ToList();
                    break;
                case "pocetak_desc":
                    putovanja = putovanja.OrderByDescending(p => p.DatumPocetka).ToList();
                    break;
                case "kraj_asc":
                    putovanja = putovanja.OrderBy(p => p.DatumZavrsetka).ToList();
                    break;
                case "kraj_desc":
                    putovanja = putovanja.OrderByDescending(p => p.DatumZavrsetka).ToList();
                    break;
                default:
                    // Podrazumevano: od najskorijih ka najdaljim
                    putovanja = putovanja.OrderBy(p => p.DatumPocetka).ToList();
                    break;
            }

            return View(putovanja);
        }



        public ActionResult Detalji(
    int? id, // obavezno nullable
    string naziv,
    string tip,
    string zvezdice,
    string bazen,
    string spa,
    string invaliditet,
    string wifi,
    int? minGostiju,
    int? maxGostiju,
    string ljubimci,
    string sortSmestaji,
    string sortJedinice,
    int? smestajId
)
        {
            if (!id.HasValue)
                return RedirectToAction("Lista"); // ako nema ID, idi nazad na listu

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == id.Value);

            if (aranzman == null)
                return HttpNotFound();


            // ========== FILTERI ZA SMEŠTAJE ==========
            var smestaji = aranzman.Smestaji?.Where(s => !s.Obrisan).ToList() ?? new List<AccommodationModel>();

            if (!string.IsNullOrEmpty(naziv))
                smestaji = smestaji.Where(s => s.Naziv.ToLower().Contains(naziv.ToLower())).ToList();

            if (!string.IsNullOrEmpty(tip))
                smestaji = smestaji.Where(s => s.Tip.ToLower().Contains(tip.ToLower())).ToList();

            if (!string.IsNullOrEmpty(zvezdice) && int.TryParse(zvezdice, out int zv))
                smestaji = smestaji.Where(s => s.BrojZvezdica == zv).ToList();

            // ✔ CheckBox logika – primeni filter samo ako je čekirano
            if (bazen == "true")
                smestaji = smestaji.Where(s => s.Bazen).ToList();

            if (spa == "true")
                smestaji = smestaji.Where(s => s.SpaCentar).ToList();

            if (invaliditet == "true")
                smestaji = smestaji.Where(s => s.InvaliditetPrilagodjeno).ToList();

            if (wifi == "true")
                smestaji = smestaji.Where(s => s.Wifi).ToList();

            // ========== SORTIRANJE SMEŠTAJA ==========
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

            // ========== FILTERI ZA JEDINICE ==========
            if (smestajId.HasValue)
            {
                var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId.Value);
                if (smestaj != null && smestaj.Jedinice != null)
                {
                    var jedinice = smestaj.Jedinice.Where(j => !j.Obrisan).ToList();

                    if (minGostiju.HasValue)
                        jedinice = jedinice.Where(j => j.DozvoljenBrojGostiju >= minGostiju.Value).ToList();

                    if (maxGostiju.HasValue)
                        jedinice = jedinice.Where(j => j.DozvoljenBrojGostiju <= maxGostiju.Value).ToList();

                    if (ljubimci == "true")
                        jedinice = jedinice.Where(j => j.DozvoljeniLjubimci).ToList();


                    // ========== SORTIRANJE JEDINICA ==========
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

            return View(aranzman);
        }



        public ActionResult Dodaj()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public ActionResult Dodaj(ArrangementModel novi)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            novi.Id = putovanja.Any() ? putovanja.Max(p => p.Id) + 1 : 1;

            // Automatski upisujemo menadžera
            novi.Kreirao = user.KorisnickoIme;

            putovanja.Add(novi);
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }


        public ActionResult Izmeni(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);

            if (aranzman == null) return HttpNotFound();

            return View(aranzman);
        }

        [HttpPost]
        public ActionResult Izmeni(ArrangementModel izmenjen)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var index = putovanja.FindIndex(p => p.Id == izmenjen.Id);

            if (index == -1) return HttpNotFound();

            putovanja[index] = izmenjen;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }

        public ActionResult Obrisi(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);

            if (aranzman == null) return HttpNotFound();

            return View(aranzman);
        }

        [HttpPost, ActionName("Obrisi")]
        public ActionResult ObrisiPotvrda(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);

            if (aranzman == null) return HttpNotFound();

            aranzman.Obrisan = true;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Lista");
        }

        // ================== SMESTAJI ==================

        // GET: Dodaj smeštaj
        public ActionResult DodajSmestaj(int arrangementId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            ViewBag.ArrangementId = arrangementId;
            return View();
        }

        // POST: Dodaj smeštaj
        [HttpPost]
        public ActionResult DodajSmestaj(int arrangementId, AccommodationModel novi)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            novi.Id = aranzman.Smestaji.Any() ? aranzman.Smestaji.Max(s => s.Id) + 1 : 1;
            aranzman.Smestaji.Add(novi);

            SacuvajPutovanja(putovanja);
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // GET: Izmeni smeštaj
        public ActionResult IzmeniSmestaj(int arrangementId, int smestajId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            return View(smestaj);
        }

        // POST: Izmeni smeštaj
        [HttpPost]
        public ActionResult IzmeniSmestaj(int arrangementId, AccommodationModel izmenjen)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var index = aranzman.Smestaji.FindIndex(s => s.Id == izmenjen.Id);
            if (index == -1) return HttpNotFound();

            aranzman.Smestaji[index] = izmenjen;

            SacuvajPutovanja(putovanja);
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // GET: Obrisi smeštaj
        public ActionResult ObrisiSmestaj(int arrangementId, int smestajId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            return View(smestaj);
        }

        // POST: Obrisi smeštaj
        [HttpPost, ActionName("ObrisiSmestaj")]
        public ActionResult ObrisiSmestajPotvrda(int arrangementId, int smestajId)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            smestaj.Obrisan = true;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // ================== JEDINICE ==================

        // GET: Dodaj jedinicu
        public ActionResult DodajJedinicu(int arrangementId, int smestajId)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View(new AccommodationUnitModel());
        }

        [HttpPost]
        public ActionResult DodajJedinicu(int arrangementId, int smestajId, AccommodationUnitModel nova)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            if (smestaj.Jedinice == null)
                smestaj.Jedinice = new List<AccommodationUnitModel>();

            nova.Id = smestaj.Jedinice.Any() ? smestaj.Jedinice.Max(j => j.Id) + 1 : 1;
            smestaj.Jedinice.Add(nova);

            SacuvajPutovanja(putovanja);
            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // GET: Izmeni jedinicu
        public ActionResult IzmeniJedinicu(int arrangementId, int smestajId, int jedinicaId)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            var jedinica = smestaj.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View(jedinica);
        }

        [HttpPost]
        public ActionResult IzmeniJedinicu(int arrangementId, int smestajId, AccommodationUnitModel izmenjena)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            var index = smestaj.Jedinice.FindIndex(j => j.Id == izmenjena.Id);
            if (index == -1) return HttpNotFound();

            // zaštita ako je rezervisana
            if (smestaj.Jedinice[index].Rezervisana && aranzman.DatumPocetka > DateTime.Now)
            {
                TempData["Error"] = "Ne možete menjati ovu jedinicu jer je rezervisana.";
                return RedirectToAction("Detalji", new { id = arrangementId });
            }

            smestaj.Jedinice[index] = izmenjena;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

        // GET: Obrisi jedinicu
        public ActionResult ObrisiJedinicu(int arrangementId, int smestajId, int jedinicaId)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == arrangementId);
            if (aranzman == null) return HttpNotFound();

            var smestaj = aranzman.Smestaji.FirstOrDefault(s => s.Id == smestajId);
            if (smestaj == null) return HttpNotFound();

            var jedinica = smestaj.Jedinice.FirstOrDefault(j => j.Id == jedinicaId);
            if (jedinica == null) return HttpNotFound();

            ViewBag.ArrangementId = arrangementId;
            ViewBag.SmestajId = smestajId;
            return View(jedinica);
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
                TempData["Error"] = "Ne možete obrisati jer postoji aktivna rezervacija.";
                return RedirectToAction("Detalji", new { id = arrangementId });
            }

            jedinica.Obrisan = true;
            SacuvajPutovanja(putovanja);

            return RedirectToAction("Detalji", new { id = arrangementId });
        }

    }
}
