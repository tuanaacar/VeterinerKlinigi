namespace VeterinerKlinigi.Models
{
    public class KlinikAyarlari
    {
        public string Ad { get; set; } = string.Empty;
        public TimeSpan AcilisSaati { get; set; }
        public TimeSpan KapanisSaati { get; set; }
        public List<DayOfWeek> KapaliGunler { get; set; } = new();
    }
}