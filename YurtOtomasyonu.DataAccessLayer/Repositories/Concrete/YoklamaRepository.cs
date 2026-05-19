using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.DataAccessLayer.Context;
using YurtOtomasyonu.DataAccessLayer.Repositories.Abstract;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Concrete
{
    public class YoklamaRepository : GenericRepository<Yoklama>, IYoklamaRepository
    {
        public YoklamaRepository(YurtDbContext context) : base(context) { }

        public Yoklama? GetByKullaniciAndTarih(int kullaniciId, DateTime tarih)
            => _dbSet.FirstOrDefault(y => y.KullaniciId == kullaniciId
                                       && y.Tarih.Date == tarih.Date);

        public IEnumerable<Yoklama> GetYoklamalarByTarih(DateTime tarih)
            => _dbSet.Include(y => y.Kullanici)
                     .Where(y => y.Tarih.Date == tarih.Date)
                     .ToList();

        public IEnumerable<Yoklama> GetYoklamalarByKullanici(int kullaniciId)
            => _dbSet.Where(y => y.KullaniciId == kullaniciId)
                     .OrderByDescending(y => y.Tarih)
                     .ToList();

        public bool YoklamaVarMi(int kullaniciId, DateTime tarih)
            => _dbSet.Any(y => y.KullaniciId == kullaniciId && y.Tarih.Date == tarih.Date);
    }
}
