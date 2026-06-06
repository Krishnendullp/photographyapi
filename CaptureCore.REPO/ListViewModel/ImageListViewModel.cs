using CaptureCore.DATA.Helper;
using CaptureCore.REPO.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaptureCore.REPO.ListViewModel
{
    public class ImageListViewModel : CommnModel
    {
        public List<ImageViewModel> listImage {  get; set; }
    }
}
