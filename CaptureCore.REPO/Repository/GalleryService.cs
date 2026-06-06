using System;
using CaptureCore.DATA.Context;
using CaptureCore.DATA.Entities;
using CaptureCore.REPO.Interface;
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace CaptureCore.REPO.Repository
{
    public class GalleryService : IGalleryService
    {
        private readonly CaptureDbContext _context;

        public GalleryService(CaptureDbContext context)
        {
            _context = context;
        }

        public GalleryViewModel AddGalleryImages(GalleryViewModel objModel)
        {
            try
            {
                if (objModel == null || objModel.gallerys == null)
                    throw new Exception("Invalid data");

                // 🔥 last id বের করা (empty হলে null আসবে)
                int? lastId = _context.Galleries
                                      .OrderByDescending(x => x.Id)
                                      .Select(x => (int?)x.Id)
                                      .FirstOrDefault();

                int newId = (lastId ?? 0) + 1; // ✅ null হলে 0 ধরে +1

                var entity = new Gallery
                {
                    Id = newId,
                    CategoriesId = objModel.gallerys.CategoriesId,
                    Title = objModel.gallerys.Title,
                    Image = objModel.gallerys.Image,
                    CreatedOn = DateTime.Now
                };

                _context.Galleries.Add(entity);
                _context.SaveChanges();

                objModel.gallerys.Id = entity.Id;
                objModel.Faliur = false;
                objModel.Message = "Success";

            }
            catch (Exception ex)
            {
                objModel.Faliur = true;
                objModel.Message = ex.Message.ToString();
                throw;

            }

            return objModel;
        }

        public ImageViewModel DeletePhotosById(ImageViewModel objModel)
        {
            try
            {
                var data = _context.Galleries.FirstOrDefault(x => x.Id == objModel.PhotoId && x.IsActive == true);
                if (data != null)
                {
                    data.IsActive = false;
                }

                _context.SaveChanges();
              
                objModel.Faliur = false;
                objModel.Message = "Success";
            }
            catch(Exception ex) 
            {
                objModel.Faliur = true;
                objModel.Message = ex.Message.ToString();
            }
            return objModel;
        }

        public ImageListViewModel GetAllImage(ImageViewModel objModel)
        {
            ImageListViewModel objList = new();

            objList.listImage = new List<ImageViewModel>();
            try
            {
                // ১. ক্যাটাগরি ধরে গ্রুপ করে প্রতিটা ক্যাটাগরির লেটেস্ট (সর্বশেষ) ছবিটা তুলে আনা হচ্ছে
                var groupedData = _context.Categories
                .Select(c => new
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    // ওই ক্যাটাগরির আন্ডারে থাকা সব ছবির মধ্যে থেকে লেটেস্ট ছবিটা ফিল্টার করা হচ্ছে
                    LatestPhoto = _context.Galleries // তোর গ্যালারি (photos) টেবিল
                   .Where(g => g.CategoriesId == c.Id)
                   .OrderByDescending(g => g.Id) // লেটেস্ট আইডি সবার আগে
                    .Select(g => new
                    {
                        g.Id,
                        g.Title,
                        g.Image,
                        g.CreatedOn
                    })
                   .FirstOrDefault() // শুধু প্রথম (লেটেস্ট) ছবিটা নেবে
                })
                    .Where(x => x.LatestPhoto != null) // যেসব ক্যাটাগরিতে অন্তত ১টা ছবি আছে শুধু সেগুলোই নেবে
                    .ToList();

                // ২. ডাটাবেসের ডেটাকে লুপ চালিয়ে তোর হুবহু ImageViewModel - এর লিস্টে ম্যাপ করা হলো
                objList.listImage = groupedData.Select(x => new ImageViewModel
                {
                    CategoryId = x.CategoryId,
                    CategoryName = x.CategoryName ?? "Unknown",
                    PhotoId = x.LatestPhoto.Id,
                    PhotoTitle = x.LatestPhoto.Title ?? "Untitled",
                    PhotoCreatedOn = x.LatestPhoto.CreatedOn,
                    // byte[] ইমেজকে সরাসরি Base64 স্ট্রিং-এ কনভার্ট করে তোর Image প্রপার্টিতে সেট করা হলো 🔥
                    Image = x.LatestPhoto.Image != null ? Convert.ToBase64String(x.LatestPhoto.Image) : ""
                }).ToList();
            }
            catch (Exception ex)
            {
                objModel.Faliur = true;
                objModel.Message += ex.Message.ToString();
                throw;
            }
            return objList;
        }

        public GalleryListViewModel GetGalleryImages(GalleryViewModel objModel)
        {
            var result = new GalleryListViewModel();

            try
            {
                var data = _context.Galleries.Include(g => g.Category).Where(x => x.IsActive == true).ToList();

                result.listGallery = data;
                result.Faliur = false;
                result.Message = "Success";
            }
            catch (Exception ex)
            {
                result.Faliur = true;
                result.Message = ex.Message;
                throw;
            }

            return result;
        }

        public GalleryListViewModel GetGroupImages(GalleryViewModel objModel)
        {
            var result = new GalleryListViewModel();

            try
            {
                // ১. আগে ডেটাবেস থেকে সব ডেটা তুলে নিয়ে আসা
                var data = _context.Galleries
                                   .Include(g => g.Category)
                                   .ToList();

                // ২. ক্যাটাগরির নাম অনুযায়ী গ্রুপ করে Dictionary-তে কনভার্ট করা
                result.GroupedGallery = data
                    .GroupBy(g => g.Category.Name)
                    .ToDictionary(
                        group => group.Key,      // Category Name
                        group => group.ToList()  // ঐ ক্যাটাগরির ইমেজের লিস্ট
                    );
                result.Faliur = false;
                result.Message = "Success";
            }
            catch (Exception ex)
            {
                result.Faliur = true;
                result.Message = ex.Message;
                // প্রোডাকশনে throw না করে লগ করা ভালো, নাহলে রেজাল্ট অবজেক্ট রিটার্ন হবে না
            }

            return result;
        }

        public ImageListViewModel GetPhotosByCategory(ImageViewModel objModel)
        {
            ImageListViewModel objList = new ImageListViewModel();
            objList.listImage = new List<ImageViewModel>();

            try
            {
                // 🎯 ১. ফ্রন্টএন্ড থেকে আসা পেজ নাম্বার আর সাইজ নিলাম (সেফটি চেক সহ)
                int pageNum = objModel.PageNumber <= 0 ? 1 : objModel.PageNumber;
                int pageSize = objModel.PageSize <= 0 ? 5 : objModel.PageSize;

                // ২. ইনপুট মডেল থেকে ক্যাটাগরি আইডি নিয়ে ডাটাবেস থেকে ফিল্টার করা হলো
                var photosData = _context.Galleries
                    .Where(g => g.CategoriesId == objModel.CategoryId && g.IsActive == true)
                    .OrderByDescending(g => g.CreatedOn) // লেটেস্ট ছবি আগে আসবে
                    .Select(g => new
                    {
                        g.Id,
                        g.Title,
                        g.Image,
                        g.CreatedOn,
                        CategoryName = g.Category != null ? g.Category.Name : ""
                    })
                    // 🎯 ৩. সার্ভার সাইড প্যাজিনেশনের আসল ম্যাজিক লজিক
                    // ফ্রন্টএন্ড যদি পাঠায় PageNumber=2, PageSize=5 -> (2-1)*5 = প্রথম ৫টা স্কিপ করে পরের ৫টা নেবে
                    .Skip((pageNum - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // ৪. ডাটাবেস থেকে আসা ৫টি ছবিকে ImageViewModel-এর লিস্টে ম্যাপ করা হলো
                objList.listImage = photosData.Select(x => new ImageViewModel
                {
                    CategoryId = objModel.CategoryId,
                    CategoryName = x.CategoryName,
                    PhotoId = x.Id,
                    PhotoTitle = x.Title ?? "Untitled",
                    PhotoCreatedOn = x.CreatedOn,
                    // byte[] ইমেজকে সরাসরি Base64 স্ট্রিং-এ কনভার্ট করা হলো
                    Image = x.Image != null ? Convert.ToBase64String(x.Image) : ""
                }).ToList();

                objList.Faliur = false;
                objList.Message = $"পেজ নম্বর {pageNum}-এর ছবি সফলভাবে লোড হয়েছে ভাই!";
            }
            catch (Exception ex)
            {
                objList.Faliur = true;
                objList.Message = ex.Message.ToString();
            }

            return objList;
        }

    }
}
