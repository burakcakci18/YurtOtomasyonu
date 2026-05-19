using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.BusinessLayer.Abstract
{
    public interface IKayitService
    {
        IEnumerable<OdaKayit> GetAktifKayitlar();
        OdaKayit? GetOgrenciKaydi(int kullaniciId);
        void OdaAta(int kullaniciId, int odaId);
        void OdaBirak(int kullaniciId);
        void KayitGuncelle(OdaKayit kayit);
    }
}
