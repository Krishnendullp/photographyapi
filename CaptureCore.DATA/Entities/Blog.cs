using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaptureCore.DATA.Entities
{
    public partial  class Blog
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }    

        public string Title { get; set; }

        public string Content { get; set; }

        public byte[] PostImage { get; set; }

        public DateTime CreatedOn { get; set; }

        // Navigation
        public Categories Categories { get; set; }
    }
}
