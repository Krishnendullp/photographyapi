
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;

namespace CaptureCore.REPO.Interface
{
    public interface ILoginService
    {
        public UserViewModel LoginUser(UserViewModel objModel);
        public CategoriesListViewModel GetAllCategories(CategoriesViewModel objModel);
    }
}
