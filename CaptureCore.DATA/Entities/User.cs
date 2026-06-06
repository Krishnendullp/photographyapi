using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaptureCore.DATA.Entities
{
    public partial class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Address { get; set; }

        public string Photo { get; set; } // image convert

        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
