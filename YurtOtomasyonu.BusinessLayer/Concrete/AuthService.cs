using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.DataAccessLayer.UoW;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.BusinessLayer.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        public AuthService(IUnitOfWork uow) => _uow = uow;

        public Kullanici? Login(string kullaniciAdi, string parola)
        {
            var kullanici = _uow.Kullanicilar.GetByKullaniciAdi(kullaniciAdi);
            if (kullanici == null || !kullanici.AktifMi) return null;
            bool valid = kullanici.Parola == parola;
            return valid ? kullanici : null;
        }

        public bool KullaniciAdiMevcut(string kullaniciAdi)
            => _uow.Kullanicilar.GetByKullaniciAdi(kullaniciAdi) != null;
    }
}
