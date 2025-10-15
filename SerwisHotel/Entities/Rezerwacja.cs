namespace SerwisHotel.Entities
{
    public class Rezerwacja
    {
        public int Id { get; set; }
        public int KlientId { get; set; }
        public DateTime DataOd { get; set; }
        public DateTime DataDo { get; set; }
        public string Status { get; set; }
    }
}