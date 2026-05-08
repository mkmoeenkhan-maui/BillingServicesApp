using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParlourPro.Models
{
    public class BusinessProfile
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string BusinessName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LogoPath { get; set; } // Path for the uploaded logo image
    }
}
