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
    public class KullaniciService : IKullaniciService
    {
        private readonly IUnitOfWork _uow;
        public KullaniciService(IUnitOfWork uow) => _uow = uow;

        public IEnumerable<Kullanici> GetAllOgrenciler() => _uow.Kullanicilar.GetOgrenciler();

        public Kullanici? GetById(int id) => _uow.Kullanicilar.GetById(id);

        public void OgrenciEkle(Kullanici kullanici)
        {
            if (string.IsNullOrWhiteSpace(kullanici.KullaniciAdi))
                throw new ArgumentException("Kullanici adi bos olamaz.");

            if (KullaniciAdiMevcutInternal(kullanici.KullaniciAdi))
                throw new UserExistException("Bu kullanici adi zaten mevcut.", kullanici);

            kullanici.Parola = kullanici.Parola;
            kullanici.Rol = Rol.Ogrenci;
            kullanici.KayitTarihi = DateTime.Now;

            _uow.Kullanicilar.Add(kullanici);
            _uow.SaveChanges();
        }

        public void OgrenciGuncelle(Kullanici kullanici)
        {
            var mevcut = _uow.Kullanicilar.GetById(kullanici.Id)
                ?? throw new KayitBulunamadiException("Kullanici bulunamadi.");
            mevcut.Ad = kullanici.Ad;
            mevcut.Soyad = kullanici.Soyad;
            mevcut.AktifMi = kullanici.AktifMi;
            _uow.Kullanicilar.Update(mevcut);
            _uow.SaveChanges();
        }

        public void OgrenciSil(int id)
        {
            var kullanici = _uow.Kullanicilar.GetById(id)
                ?? throw new KayitBulunamadiException("Kullanici bulunamadi.");
            kullanici.AktifMi = false; // Soft delete
            _uow.Kullanicilar.Update(kullanici);
            _uow.SaveChanges();
        }

        public void ParolaDegistir(int kullaniciId, string eskiParola, string yeniParola)
        {
            var kullanici = _uow.Kullanicilar.GetById(kullaniciId)
                ?? throw new KayitBulunamadiException("Kullanici bulunamadi.");

            if (kullanici.Parola != eskiParola)
                throw new InvalidOperationException("Eski parola yanlis.");

            kullanici.Parola = yeniParola;
            _uow.Kullanicilar.Update(kullanici);
            _uow.SaveChanges();
        }

        private bool KullaniciAdiMevcutInternal(string ad) =>
            _uow.Kullanicilar.GetByKullaniciAdi(ad) != null;
    }
}
