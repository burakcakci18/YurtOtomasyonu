using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Models
{
    public class YoklamaModel
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string OgrenciAdi { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public YoklamaDurumu Durum { get; set; }
        public string? Not { get; set; }

        public string DurumText => Durum switch
        {
            YoklamaDurumu.Var => "Var",
            YoklamaDurumu.Yok => "Yok",
            YoklamaDurumu.Izinli => "Izinli",
            YoklamaDurumu.Gecikti => "Gecikti",
            _ => "-"
        };
    }
}
