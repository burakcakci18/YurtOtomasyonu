using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Models
{
    public class OdaKayitModel
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int OdaId { get; set; }
        public string OgrenciAdi { get; set; } = string.Empty;
        public string OdaNo { get; set; } = string.Empty;
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public KayitDurumu KayitDurumu { get; set; }
        public string? Not { get; set; }
    }
}
