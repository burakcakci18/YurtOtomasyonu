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
    public class OdaRepository : GenericRepository<Oda>, IOdaRepository
    {
        public OdaRepository(YurtDbContext context) : base(context) { }

        public IEnumerable<Oda> GetBosOdalar()
            => _dbSet.Where(o => o.OdaDurumu == OdaDurumu.Bos && o.AktifMi).ToList();

        public IEnumerable<Oda> GetOdalarWithDoluluk()
        {
            return _dbSet
                .Include(o => o.OdaKayitlari)  
                .Where(o => o.AktifMi)
                .OrderBy(o => o.Kat)
                .ThenBy(o => o.OdaNo)
                .Select(o => new Oda
                {
                    Id = o.Id,
                    OdaNo = o.OdaNo,
                    Kat = o.Kat,
                    OdaTipi = o.OdaTipi,
                    KapasiTe = o.KapasiTe,
                    Aciklama = o.Aciklama,
                    AktifMi = o.AktifMi,
                    OdaDurumu = o.OdaDurumu,
                    // Doluluk DB'deki değil, aktif kayıt sayısından hesaplanıyor
                    MevcutDoluluk = o.OdaKayitlari
                                       .Count(k => k.KayitDurumu == KayitDurumu.Aktif)
                })
                .ToList();
        }

        public Oda? GetOdaWithKayitlar(int odaId)
            => _dbSet.Include(o => o.OdaKayitlari)
                     .ThenInclude(ok => ok.Kullanici)
                     .FirstOrDefault(o => o.Id == odaId);
    }
}
