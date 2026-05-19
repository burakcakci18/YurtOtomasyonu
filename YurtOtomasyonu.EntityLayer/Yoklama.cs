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
    public class Yoklama : IEntity
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Today;

        public YoklamaDurumu Durum { get; set; } = YoklamaDurumu.Var;

        [MaxLength(200)]
        public string? Not { get; set; }

        public DateTime KayitZamani { get; set; } = DateTime.Now;

        // Navigation
        [ForeignKey(nameof(KullaniciId))]
        public Kullanici? Kullanici { get; set; }
    }
}
