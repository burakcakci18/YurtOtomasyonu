using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.BusinessLayer.Abstract
{
    public interface IKullaniciService
    {
        IEnumerable<Kullanici> GetAllOgrenciler();
        Kullanici? GetById(int id);
        void OgrenciEkle(Kullanici kullanici);
        void OgrenciGuncelle(Kullanici kullanici);
        void OgrenciSil(int id);
        void ParolaDegistir(int kullaniciId, string eskiParola, string yeniParola);
    }
}
