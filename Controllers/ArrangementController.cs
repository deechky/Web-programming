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

        public ActionResult Lista(string tip, string lokacija, DateTime? datumPocetka)
        {
            var putovanja = UcitajPutovanja().Where(p => !p.Obrisan).ToList();

            if (!string.IsNullOrEmpty(tip))
                putovanja = putovanja.Where(p => p.Tip.ToLower().Contains(tip.ToLower())).ToList();

            if (!string.IsNullOrEmpty(lokacija))
                putovanja = putovanja.Where(p => p.Lokacija.ToLower().Contains(lokacija.ToLower())).ToList();

            if (datumPocetka.HasValue)
                putovanja = putovanja.Where(p => p.DatumPocetka.Date == datumPocetka.Value.Date).ToList();

            return View(putovanja);
        }

        public ActionResult Detalji(int? id)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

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
