using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Abstract
{
    public interface IOdaKayitRepository : IGenericRepository<OdaKayit>
    {
        OdaKayit? GetAktifKayitByKullanici(int kullaniciId);
        IEnumerable<OdaKayit> GetKayitlarByOda(int odaId);
        IEnumerable<OdaKayit> GetAktifKayitlarWithDetails();
    }
}
