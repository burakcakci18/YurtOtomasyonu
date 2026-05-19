using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YurtOtomasyonu.DataAccessLayer.Exceptions
{
    public class YoklamaZatenVarException : Exception
    {
        public int KullaniciId { get; set; }
        public DateTime Tarih { get; set; }
        public YoklamaZatenVarException(string message, int kullaniciId, DateTime tarih)
            : base(message)
        {
            KullaniciId = kullaniciId;
            Tarih = tarih;
        }
    }
}
