using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    internal class AppData
    {
        public static BankDBEntities db = new BankDBEntities();
        public static Users CurrentUser { get; set; }
    }
}
