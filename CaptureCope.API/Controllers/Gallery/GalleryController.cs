using CaptureCore.REPO.Interface;
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CaptureCore.API.Controllers.Gallery
{
    [Route("api/[controller]")]
    [ApiController]
    public class GalleryController : ControllerBase
    {
        private readonly IGalleryService _service;

        public GalleryController(IGalleryService service)
        {
            _service = service;
        }

        [HttpPost("addGalleryImages")]
        public GalleryViewModel AddGalleryImages(GalleryViewModel objModel)
        {
            return _service.AddGalleryImages(objModel);
        }

        [HttpPost("getGalleryImages")]
        public GalleryListViewModel GetGalleryImages(GalleryViewModel objModel)
        {
            return _service.GetGalleryImages(objModel);
        }

        [HttpPost("getGroupImages")]
        public GalleryListViewModel GetGroupImages(GalleryViewModel objModel)
        {
            return _service.GetGroupImages(objModel);
        }

        [HttpPost("getAllImage")]
        public ImageListViewModel GetAllImage(ImageViewModel objModel)
        {
            return _service.GetAllImage(objModel);
        }

        [HttpPost("getPhotosByCategory")]
        public ImageListViewModel GetPhotosByCategory(ImageViewModel objModel)
        {
            return _service.GetPhotosByCategory(objModel);
        }

        [HttpPost("deletePhotosById")]
        public ImageViewModel DeletePhotosById(ImageViewModel objModel)
        {
            return _service.DeletePhotosById(objModel);
        }
    }
}
