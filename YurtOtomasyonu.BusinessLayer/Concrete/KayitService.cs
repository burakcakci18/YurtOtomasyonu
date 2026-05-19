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
    public class KayitService : IKayitService
    {
        private readonly IUnitOfWork _uow;
        public KayitService(IUnitOfWork uow) => _uow = uow;

        public IEnumerable<OdaKayit> GetAktifKayitlar()
            => _uow.OdaKayitlari.GetAktifKayitlarWithDetails();

        public OdaKayit? GetOgrenciKaydi(int kullaniciId)
            => _uow.OdaKayitlari.GetAktifKayitByKullanici(kullaniciId);

        public void OdaAta(int kullaniciId, int odaId)
        {
            // Aktif kayıt var mı?
            var mevcutKayit = _uow.OdaKayitlari.GetAktifKayitByKullanici(kullaniciId);
            if (mevcutKayit != null)
                throw new InvalidOperationException("Öğrencinin zaten aktif bir oda kaydı var.");

            // Oda müsait mi?
            var oda = _uow.Odalar.GetById(odaId)
                ?? throw new KayitBulunamadiException("Oda bulunamadı.");
            if (oda.MevcutDoluluk >= oda.KapasiTe)
                throw new OdaDoluException($"Oda {oda.OdaNo} dolu.", oda);

            // Eski pasif kaydı sil — unique constraint ihlalini önler
            var eskiKayit = _uow.OdaKayitlari
                .GetFirstOrDefault(k => k.KullaniciId == kullaniciId);
            if (eskiKayit != null)
                _uow.OdaKayitlari.Delete(eskiKayit);

            // Yeni kayıt ekle
            var kayit = new OdaKayit
            {
                KullaniciId = kullaniciId,
                OdaId = odaId,
                BaslangicTarihi = DateTime.Now,
                KayitDurumu = KayitDurumu.Aktif
            };

            oda.MevcutDoluluk++;
            oda.OdaDurumu = oda.MevcutDoluluk >= oda.KapasiTe ? OdaDurumu.Dolu : OdaDurumu.Bos;

            _uow.OdaKayitlari.Add(kayit);
            _uow.Odalar.Update(oda);
            _uow.SaveChanges();
        }

        public void OdaBirak(int kullaniciId)
        {
            var kayit = _uow.OdaKayitlari.GetAktifKayitByKullanici(kullaniciId)
                ?? throw new KayitBulunamadiException("Aktif kayit bulunamadi.");

            kayit.KayitDurumu = KayitDurumu.Pasif;
            kayit.BitisTarihi = DateTime.Now;

            var oda = _uow.Odalar.GetById(kayit.OdaId);
            if (oda != null)
            {
                oda.MevcutDoluluk = Math.Max(0, oda.MevcutDoluluk - 1);
                oda.OdaDurumu = OdaDurumu.Bos;
                _uow.Odalar.Update(oda);
            }

            _uow.OdaKayitlari.Update(kayit);
            _uow.SaveChanges();
        }

        public void KayitGuncelle(OdaKayit kayit)
        {
            _uow.OdaKayitlari.Update(kayit);
            _uow.SaveChanges();
        }
    }
}
