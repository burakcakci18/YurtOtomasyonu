using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Models
{
    // Login için kullanılan geçici session modeli
    public class SessionModel
    {
        public static SessionModel? Current { get; set; }

        public int KullaniciId { get; set; }
        public string TamAd { get; set; } = string.Empty;
        public string KullaniciAdi { get; set; } = string.Empty;
        public Rol Rol { get; set; }
    }
}
