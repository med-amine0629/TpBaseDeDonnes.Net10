using databasetp.Models;
using databasetp.ViewModel;

namespace databasetp.Mappers
{
    public class CategoryMapper
    {
        public static CategoryModel ToCategoryModel(CategoryVM vm)
        {
            CategoryModel model = new CategoryModel();
            model.id = vm.id;
            model.libelle = vm.libelle;
            return model;
        }
    }
}
