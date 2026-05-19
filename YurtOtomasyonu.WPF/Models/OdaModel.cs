using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Models
{
    public class OdaModel
    {
        public int Id { get; set; }
        public string OdaNo { get; set; } = string.Empty;
        public int Kat { get; set; }
        public OdaTipi OdaTipi { get; set; }
        public OdaDurumu OdaDurumu { get; set; }
        public int KapasiTe { get; set; }
        public int MevcutDoluluk { get; set; }
        public double DolulukYuzdesi { get; set; }
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; }

        public string DolulukText => $"{MevcutDoluluk}/{KapasiTe}";
        public string DurumText => OdaDurumu switch
        {
            OdaDurumu.Bos => "Bos",
            OdaDurumu.Dolu => "Dolu",
            OdaDurumu.Rezerve => "Rezerve",
            OdaDurumu.Bakim => "Bakim",
            _ => "-"
        };
    }
}
