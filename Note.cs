using System;

namespace REZERVASYON_2._0.Models
{
    /// <summary>
    /// "Notlar" ekranı için basit not modeli.
    /// </summary>
    public class Note
    {
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ModifiedAt { get; set; } = DateTime.Now;
    }
}
