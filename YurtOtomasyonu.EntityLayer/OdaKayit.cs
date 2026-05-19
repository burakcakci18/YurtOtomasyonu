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
    public class OdaKayit : IEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        public int OdaId { get; set; }

        public DateTime BaslangicTarihi { get; set; } = DateTime.Now;
        public DateTime? BitisTarihi { get; set; }

        public KayitDurumu KayitDurumu { get; set; } = KayitDurumu.Aktif;

        [MaxLength(300)]
        public string? Not { get; set; }

        // Navigation
        [ForeignKey(nameof(KullaniciId))]
        public Kullanici? Kullanici { get; set; }

        [ForeignKey(nameof(OdaId))]
        public Oda? Oda { get; set; }
    }
}
