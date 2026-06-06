using CaptureCore.DATA.Context;
using CaptureCore.REPO.Interface;
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;

namespace CaptureCore.REPO.Repository
{
    public class LoginService : ILoginService
    {
        private readonly CaptureDbContext _context;

        public LoginService(CaptureDbContext context)
        {
            _context = context;
        }

        public CategoriesListViewModel GetAllCategories(CategoriesViewModel objModel)
        {
            CategoriesListViewModel objList = new();
            try
            {
              var data = _context.Categories.ToList();

                    objList.listCategories = data;
                    objList.Faliur = false;
                    objList.Message = "Data fetched successfully";
                
            }
            catch (Exception ex)
            {
                objList.Faliur = true;
                objList.Message = ex.Message;
            }

            return objList;
        }

        public UserViewModel LoginUser(UserViewModel objModel)
        {
            // 1. Check user by email

            try
            {
                var user = _context.Users.FirstOrDefault(x => x.Email == objModel.users.Email 
                                                              && x.Password == objModel.users.Password);

                if (user == null)
                {
                    return null; // or throw exception
                }
                objModel.Faliur = false;
                objModel.Message = "success";

                return objModel;
            } 
            catch (Exception ex) 
            { 
                throw new Exception( ex.ToString() );
            }
            
        }
    }
}
