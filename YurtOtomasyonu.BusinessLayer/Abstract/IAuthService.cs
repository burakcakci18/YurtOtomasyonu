using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.BusinessLayer.Abstract
{
    public interface IAuthService
    {
        Kullanici? Login(string kullaniciAdi, string parola);
        bool KullaniciAdiMevcut(string kullaniciAdi);
    }
}
