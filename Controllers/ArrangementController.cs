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

        public ActionResult Detalji(int id)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
                return HttpNotFound();

            return View(aranzman);
        }

        // LISTA SA PRETRAGOM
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

        // GET: Dodaj aranžman
        public ActionResult Dodaj()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        // POST: Dodaj aranžman
        [HttpPost]
        public ActionResult Dodaj(ArrangementModel novi)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();

            // dodeli novi Id
            novi.Id = putovanja.Any() ? putovanja.Max(p => p.Id) + 1 : 1;

            putovanja.Add(novi);
            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            return RedirectToAction("Lista");
        }

        // GET: Izmeni aranžman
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

        // POST: Izmeni aranžman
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

            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            return RedirectToAction("Lista");
        }

        // GET: Obrisi aranžman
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

        // POST: Potvrdi brisanje
        // POST: Potvrdi brisanje
        [HttpPost, ActionName("Obrisi")]
        public ActionResult ObrisiPotvrda(int id)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Menadzer)
                return RedirectToAction("Login", "Auth");

            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(p => p.Id == id);

            if (aranzman == null) return HttpNotFound();

            // 🔹 logičko brisanje
            aranzman.Obrisan = true;

            System.IO.File.WriteAllText(putovanjaPath, JsonConvert.SerializeObject(putovanja, Formatting.Indented));

            return RedirectToAction("Lista");
        }

    }
}
