using SerwisHotel.Entities;

namespace SerwisHotel.Services
{
    public class RezerwacjaService
    {
        private static List<Rezerwacja> _rezerwacje = new();
        private static int _idCounter = 1;

        public List<Rezerwacja> GetAll() => _rezerwacje;

        public Rezerwacja Create(Rezerwacja r)
        {
            r.Id = _idCounter++;
            r.Status = "Potwierdzona";
            _rezerwacje.Add(r);
            return r;
        }

        public bool Anuluj(int id)
        {
            var r = _rezerwacje.FirstOrDefault(x => x.Id == id);
            if (r == null) return false;
            r.Status = "Anulowana";
            return true;
        }
    }
}