namespace databasetp.Models
{
    public class CategoryModel
    {
        public int id { get; set; }
        public  String libelle { get; set; }
        public CategoryModel()
        {

        }
        public CategoryModel(int id, string libelle)
        {
            this.id = id;
            this.libelle = libelle;
        }
    }
    
}
