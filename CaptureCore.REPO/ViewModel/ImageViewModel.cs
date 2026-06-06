using CaptureCore.DATA.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaptureCore.REPO.ViewModel
{
    public class ImageViewModel : CommnModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int PhotoId { get; set; }
        public string PhotoTitle { get; set; }
        public string Image { get; set; } // 🔥 কভার ইমেজের Base64 স্ট্রিং
        public DateTime PhotoCreatedOn { get; set; }
    }
}
