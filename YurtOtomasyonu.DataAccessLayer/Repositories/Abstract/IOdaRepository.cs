using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Abstract
{
    public interface IOdaRepository : IGenericRepository<Oda>
    {
        IEnumerable<Oda> GetBosOdalar();
        IEnumerable<Oda> GetOdalarWithDoluluk();
        Oda? GetOdaWithKayitlar(int odaId);
    }
}
