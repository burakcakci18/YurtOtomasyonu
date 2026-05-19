using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.BusinessLayer.Abstract
{
    public interface IYoklamaService
    {
        IEnumerable<Yoklama> GetBugunYoklamalar();
        IEnumerable<Yoklama> GetTarihYoklamalar(DateTime tarih);
        IEnumerable<Yoklama> GetOgrenciYoklamalar(int kullaniciId);
        void YoklamaAl(int kullaniciId, YoklamaDurumu durum, string? not = null);
        void TopluYoklamaAl(IEnumerable<(int KullaniciId, YoklamaDurumu Durum)> yoklamalar);
        void YoklamaGuncelle(Yoklama yoklama);
        bool BugunYoklamaVerildiMi(int kullaniciId);
    }
}
