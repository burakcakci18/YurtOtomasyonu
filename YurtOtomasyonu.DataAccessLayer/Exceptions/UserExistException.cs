using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;

namespace YurtOtomasyonu.DataAccessLayer.Exceptions
{
    public class UserExistException : Exception
    {
        public Kullanici? Item { get; set; }
        public UserExistException(string message) : base(message) { }
        public UserExistException(string message, Kullanici item) : base(message) => Item = item;
    }
}
