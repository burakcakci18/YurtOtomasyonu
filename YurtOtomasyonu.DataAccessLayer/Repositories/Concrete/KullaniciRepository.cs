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
    public class KullaniciRepository : GenericRepository<Kullanici>, IKullaniciRepository
    {
        public KullaniciRepository(YurtDbContext context) : base(context) { }

        public Kullanici? GetByKullaniciAdi(string kullaniciAdi)
            => _dbSet.FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi);

        public IEnumerable<Kullanici> GetOgrenciler()
            => _dbSet.Where(k => k.Rol == Rol.Ogrenci).ToList();

        public IEnumerable<Kullanici> GetAktifOgrenciler()
            => _dbSet.Where(k => k.Rol == Rol.Ogrenci && k.AktifMi).ToList();
    }
}
