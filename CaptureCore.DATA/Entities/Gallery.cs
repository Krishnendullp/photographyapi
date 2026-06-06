using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaptureCore.DATA.Entities
{
    public partial class Gallery
    {
        public int Id { get; set; }

        public int CategoriesId { get; set; }  // FK

        public string Title { get; set; }

        public byte[] Image { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedOn { get; set; }

        // Navigation
        public Categories? Category { get; set; } = null;
    }
}
