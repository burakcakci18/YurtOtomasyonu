using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.DataAccessLayer.Context;
using YurtOtomasyonu.DataAccessLayer.Repositories.Abstract;
using YurtOtomasyonu.DataAccessLayer.Repositories.Concrete;

namespace YurtOtomasyonu.DataAccessLayer.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly YurtDbContext _context;

        private IKullaniciRepository? _kullanicilar;
        private IOdaRepository? _odalar;
        private IOdaKayitRepository? _odaKayitlari;
        private IYoklamaRepository? _yoklamalar;

        public UnitOfWork(YurtDbContext context)
        {
            _context = context;
        }

        // Lazy initialization
        public IKullaniciRepository Kullanicilar
            => _kullanicilar ??= new KullaniciRepository(_context);

        public IOdaRepository Odalar
            => _odalar ??= new OdaRepository(_context);

        public IOdaKayitRepository OdaKayitlari
            => _odaKayitlari ??= new OdaKayitRepository(_context);

        public IYoklamaRepository Yoklamalar
            => _yoklamalar ??= new YoklamaRepository(_context);

        public int SaveChanges() => _context.SaveChanges();

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
