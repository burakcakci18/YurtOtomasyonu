using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.BusinessLayer.Abstract
{
    public interface IOdaService
    {
        IEnumerable<Oda> GetAllOdalar();
        IEnumerable<Oda> GetBosOdalar();
        Oda? GetById(int id);
        void OdaEkle(Oda oda);
        void OdaGuncelle(Oda oda);
        void OdaSil(int id);
        Oda? GetOdaDetay(int odaId);
    }
}
