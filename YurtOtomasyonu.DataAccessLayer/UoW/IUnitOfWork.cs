using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.DataAccessLayer.Repositories.Abstract;

namespace YurtOtomasyonu.DataAccessLayer.UoW
{
    public interface IUnitOfWork : IDisposable
    {
        IKullaniciRepository Kullanicilar { get; }
        IOdaRepository Odalar { get; }
        IOdaKayitRepository OdaKayitlari { get; }
        IYoklamaRepository Yoklamalar { get; }

        int SaveChanges();
        Task<int> SaveChangesAsync();
    }
}
