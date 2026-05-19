using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.DataAccessLayer.Context;
using YurtOtomasyonu.DataAccessLayer.Repositories.Abstract;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Concrete
{
    public class OdaKayitRepository : GenericRepository<OdaKayit>, IOdaKayitRepository
    {
        public OdaKayitRepository(YurtDbContext context) : base(context) { }

        public OdaKayit? GetAktifKayitByKullanici(int kullaniciId)
            => _dbSet.Include(ok => ok.Oda)
                     .FirstOrDefault(ok => ok.KullaniciId == kullaniciId
                                        && ok.KayitDurumu == KayitDurumu.Aktif);

        public IEnumerable<OdaKayit> GetKayitlarByOda(int odaId)
            => _dbSet.Include(ok => ok.Kullanici)
                     .Where(ok => ok.OdaId == odaId && ok.KayitDurumu == KayitDurumu.Aktif)
                     .ToList();

        public IEnumerable<OdaKayit> GetAktifKayitlarWithDetails()
            => _dbSet.Include(ok => ok.Kullanici)
                     .Include(ok => ok.Oda)
                     .Where(ok => ok.KayitDurumu == KayitDurumu.Aktif)
                     .ToList();
    }
}
