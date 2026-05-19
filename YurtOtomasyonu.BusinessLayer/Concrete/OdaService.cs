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
    public class OdaService : IOdaService
    {
        private readonly IUnitOfWork _uow;
        public OdaService(IUnitOfWork uow) => _uow = uow;

        public IEnumerable<Oda> GetAllOdalar() => _uow.Odalar.GetOdalarWithDoluluk();
        public IEnumerable<Oda> GetBosOdalar() => _uow.Odalar.GetBosOdalar();
        public Oda? GetById(int id) => _uow.Odalar.GetById(id);
        public Oda? GetOdaDetay(int odaId) => _uow.Odalar.GetOdaWithKayitlar(odaId);

        public void OdaEkle(Oda oda)
        {
            if (_uow.Odalar.GetFirstOrDefault(o => o.OdaNo == oda.OdaNo) != null)
                throw new InvalidOperationException($"'{oda.OdaNo}' numarali oda zaten mevcut.");
            _uow.Odalar.Add(oda);
            _uow.SaveChanges();
        }

        public void OdaGuncelle(Oda oda)
        {
            var mevcut = _uow.Odalar.GetById(oda.Id)
                ?? throw new KayitBulunamadiException("Oda bulunamadı.");

            // Mevcut aktif öğrenci sayısını hesapla
            var aktifOgrenciSayisi = _uow.OdaKayitlari
                .GetWhere(k => k.OdaId == oda.Id && k.KayitDurumu == KayitDurumu.Aktif)
                .Count();

            // Yeni kapasite mevcut öğrenci sayısından az olamaz
            if (oda.KapasiTe < aktifOgrenciSayisi)
                throw new InvalidOperationException(
                    $"Kapasite {aktifOgrenciSayisi} öğrenci içeren odadan küçük olamaz. " +
                    $"Önce öğrencileri odadan çıkarın.");

            mevcut.OdaNo = oda.OdaNo;
            mevcut.Kat = oda.Kat;
            mevcut.OdaTipi = oda.OdaTipi;
            mevcut.KapasiTe = oda.KapasiTe;
            mevcut.Aciklama = oda.Aciklama;
            mevcut.AktifMi = oda.AktifMi;

            // Doluluk durumunu otomatik güncelle
            mevcut.MevcutDoluluk = aktifOgrenciSayisi;
            mevcut.OdaDurumu = aktifOgrenciSayisi >= oda.KapasiTe
                ? OdaDurumu.Dolu : OdaDurumu.Bos;

            _uow.Odalar.Update(mevcut);
            _uow.SaveChanges();
        }

        public void OdaSil(int id)
        {
            var oda = _uow.Odalar.GetById(id) ?? throw new KayitBulunamadiException("Oda bulunamadi.");
            oda.AktifMi = false;
            _uow.Odalar.Update(oda);
            _uow.SaveChanges();
        }
    }
}
