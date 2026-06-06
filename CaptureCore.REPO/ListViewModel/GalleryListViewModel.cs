using System;
using CaptureCore.DATA.Entities;
using CaptureCore.DATA.Helper;

namespace CaptureCore.REPO.ListViewModel
{
    public class GalleryListViewModel : CommnModel
    {
        public List<Gallery> listGallery {  get; set; }
        public Dictionary<string, List<Gallery>> GroupedGallery { get; set; }
    }
}
