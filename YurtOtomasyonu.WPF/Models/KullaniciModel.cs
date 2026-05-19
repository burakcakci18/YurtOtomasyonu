using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Models
{
    public class KullaniciModel
    {
        public int Id { get; set; }
        public string TamAd { get; set; } = string.Empty;
        public string KullaniciAdi { get; set; } = string.Empty;
        public Rol Rol { get; set; }
        public bool AktifMi { get; set; }
        public DateTime KayitTarihi { get; set; }
        public string OdaNo { get; set; } = "-";
    }
}
