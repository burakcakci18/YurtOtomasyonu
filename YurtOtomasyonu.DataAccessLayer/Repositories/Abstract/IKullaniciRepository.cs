using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Abstract
{
    public interface IKullaniciRepository : IGenericRepository<Kullanici>
    {
        Kullanici? GetByKullaniciAdi(string kullaniciAdi);
        IEnumerable<Kullanici> GetOgrenciler();
        IEnumerable<Kullanici> GetAktifOgrenciler();
    }
}
