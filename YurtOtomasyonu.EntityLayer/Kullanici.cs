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
    public class Kullanici : IEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Soyad { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required]
        public string Parola { get; set; } = string.Empty;

        public Rol Rol { get; set; } = Rol.Ogrenci;

        public bool AktifMi { get; set; } = true;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Navigation
        public OdaKayit? OdaKayit { get; set; }
        public ICollection<Yoklama> Yoklamalar { get; set; } = new List<Yoklama>();
    }
}
