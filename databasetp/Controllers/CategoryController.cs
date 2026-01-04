using databasetp.Mappers;
using databasetp.Models;
using databasetp.Repo;
using databasetp.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace databasetp.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult All()
        {
            List<CategoryModel> list = CategoryRepo.SelectAll();
            return View(list);
        }
        public IActionResult insert()
        {
            return View();
        }
        [HttpPost]
        public IActionResult insert(CategoryVM vm)
        {
            CategoryModel model = CategoryMapper.ToCategoryModel(vm);
            CategoryRepo.InsertToCategory(model);
            return RedirectToAction(nameof(All));
        }
        public IActionResult delete(int id)
        {
            CategoryRepo.deletefromcategory(id);
            return RedirectToAction(nameof(All));
        }
        public IActionResult update(int id)
        {
            CategoryModel model = CategoryRepo.GetOneLibelle(id);
            return View(model);
        }
        [HttpPost]
        public IActionResult update(CategoryVM vm)
        {
            CategoryModel model = CategoryMapper.ToCategoryModel(vm);
            CategoryRepo.UpdateFromCategory(model);
            return RedirectToAction(nameof(All));
        }
    }
}
