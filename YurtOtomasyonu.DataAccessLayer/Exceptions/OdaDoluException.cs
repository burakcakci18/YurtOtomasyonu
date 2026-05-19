using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Exceptions
{
    public class OdaDoluException : Exception
    {
        public Oda? Item { get; set; }
        public OdaDoluException(string message) : base(message) { }
        public OdaDoluException(string message, Oda item) : base(message) => Item = item;
    }
}
