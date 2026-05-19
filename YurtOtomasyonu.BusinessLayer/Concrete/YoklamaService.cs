using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.DataAccessLayer.Exceptions;
using YurtOtomasyonu.DataAccessLayer.UoW;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.BusinessLayer.Concrete
{
    public class YoklamaService : IYoklamaService
    {
        private readonly IUnitOfWork _uow;
        public YoklamaService(IUnitOfWork uow) => _uow = uow;

        public IEnumerable<Yoklama> GetBugunYoklamalar()
            => _uow.Yoklamalar.GetYoklamalarByTarih(DateTime.Today);

        public IEnumerable<Yoklama> GetTarihYoklamalar(DateTime tarih)
            => _uow.Yoklamalar.GetYoklamalarByTarih(tarih);

        public IEnumerable<Yoklama> GetOgrenciYoklamalar(int kullaniciId)
            => _uow.Yoklamalar.GetYoklamalarByKullanici(kullaniciId);

        public void YoklamaAl(int kullaniciId, YoklamaDurumu durum, string? not = null)
        {
            if (_uow.Yoklamalar.YoklamaVarMi(kullaniciId, DateTime.Today))
                throw new YoklamaZatenVarException("Bu ogrenci icin bugun zaten yoklama verilmis.", kullaniciId, DateTime.Today);

            var yoklama = new Yoklama
            {
                KullaniciId = kullaniciId,
                Tarih = DateTime.Today,
                Durum = durum,
                Not = not,
                KayitZamani = DateTime.Now
            };

            _uow.Yoklamalar.Add(yoklama);
            _uow.SaveChanges();
        }

        public void TopluYoklamaAl(IEnumerable<(int KullaniciId, YoklamaDurumu Durum)> yoklamalar)
        {
            foreach (var (kullaniciId, durum) in yoklamalar)
            {
                if (!_uow.Yoklamalar.YoklamaVarMi(kullaniciId, DateTime.Today))
                {
                    _uow.Yoklamalar.Add(new Yoklama
                    {
                        KullaniciId = kullaniciId,
                        Tarih = DateTime.Today,
                        Durum = durum,
                        KayitZamani = DateTime.Now
                    });
                }
            }
            _uow.SaveChanges();
        }

        public void YoklamaGuncelle(Yoklama yoklama)
        {
            // Mevcut entity'yi DB'den çek, üzerini güncelle
            var mevcut = _uow.Yoklamalar.GetById(yoklama.Id)
                ?? throw new KayitBulunamadiException("Yoklama bulunamadı.");

            mevcut.Durum = yoklama.Durum;
            mevcut.Not = yoklama.Not;
            mevcut.KayitZamani = DateTime.Now;

            _uow.Yoklamalar.Update(mevcut);
            _uow.SaveChanges();
        }

        public bool BugunYoklamaVerildiMi(int kullaniciId)
            => _uow.Yoklamalar.YoklamaVarMi(kullaniciId, DateTime.Today);
    }
}

