using System;
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;

namespace CaptureCore.REPO.Interface
{
    public interface IGalleryService
    {
        public GalleryViewModel AddGalleryImages(GalleryViewModel objModel);
        public GalleryListViewModel GetGalleryImages(GalleryViewModel objModel);
        public GalleryListViewModel GetGroupImages(GalleryViewModel objModel);
        public ImageListViewModel GetAllImage(ImageViewModel objModel);
        public ImageListViewModel GetPhotosByCategory(ImageViewModel objModel);
        public ImageViewModel DeletePhotosById(ImageViewModel objModel);
    }
}
