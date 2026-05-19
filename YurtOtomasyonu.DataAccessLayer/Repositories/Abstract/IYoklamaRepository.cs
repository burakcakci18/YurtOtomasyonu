using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Abstract
{
    public interface IYoklamaRepository : IGenericRepository<Yoklama>
    {
        Yoklama? GetByKullaniciAndTarih(int kullaniciId, DateTime tarih);
        IEnumerable<Yoklama> GetYoklamalarByTarih(DateTime tarih);
        IEnumerable<Yoklama> GetYoklamalarByKullanici(int kullaniciId);
        bool YoklamaVarMi(int kullaniciId, DateTime tarih);
    }
}
