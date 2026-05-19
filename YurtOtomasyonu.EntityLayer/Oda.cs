using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Base;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.EntityLayer
{
    public class Oda : IEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public string OdaNo { get; set; } = string.Empty;

        public int Kat { get; set; }

        public OdaTipi OdaTipi { get; set; } = OdaTipi.Iki;

        public OdaDurumu OdaDurumu { get; set; } = OdaDurumu.Bos;

        public int KapasiTe { get; set; } = 2;

        public int MevcutDoluluk { get; set; } = 0;

        [MaxLength(200)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        // Navigation
        public ICollection<OdaKayit> OdaKayitlari { get; set; } = new List<OdaKayit>();
    }
}
