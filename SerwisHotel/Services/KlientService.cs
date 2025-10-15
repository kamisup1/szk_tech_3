using SerwisHotel.Entities;
using System.Xml.Linq;

namespace SerwisHotel.Services
{
    public class KlientService
    {
        private static List<Klient> _klienci = new();
        private static int _idCounter = 1;

        public List<Klient> GetAll() => _klienci;

        public Klient? GetById(int id) => _klienci.FirstOrDefault(k => k.Id == id);

        public Klient Create(Klient klient)
        {
            klient.Id = _idCounter++;
            _klienci.Add(klient);
            return klient;
        }

        public bool Delete(int id)
        {
            var klient = GetById(id);
            if (klient == null) return false;
            _klienci.Remove(klient);
            return true;
        }
    }
}