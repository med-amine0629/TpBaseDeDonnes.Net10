using databasetp.Models;
using MySql.Data.MySqlClient;
using Mysqlx.Session;
using System.Runtime.CompilerServices;

namespace databasetp.Repo
{
    public class CategoryRepo
    {
        public static MySqlConnection dbcoon()
        {
            MySqlConnection conn = new MySqlConnection(
                "Server=localhost;Port=3306;Database=ado.net;Uid=root;"
            );
            return conn;
        }
        public static List<CategoryModel> SelectAll()
        {
            MySqlConnection coon = dbcoon();
            coon.Open();
            MySqlCommand cmd = new MySqlCommand("Select * from Category", coon);
            MySqlDataReader rd = cmd.ExecuteReader();
            List<CategoryModel> list = new List<CategoryModel>();
            while (rd.Read())
            {

                CategoryModel model = new CategoryModel();
                model.id = rd.GetInt32("id");
                model.libelle = rd.GetString("libelle");
                list.Add(model);
            }
            rd.Close();
            coon.Close();
            return list;
        }
        public static void InsertToCategory(CategoryModel model)
        {
            int id = model.id;
            String libelle = model.libelle;
            MySqlConnection coon = dbcoon();
            coon.Open();
            MySqlCommand cmd = new MySqlCommand("INSERT INTO category (libelle) VALUES (@libelle)", coon);
            cmd.Parameters.AddWithValue("@libelle", libelle);
            cmd.ExecuteNonQuery();
            coon.Close();

        }
        public static void deletefromcategory(int id)
        {
            MySqlConnection coon = dbcoon();
            coon.Open();
            MySqlCommand cmd = new MySqlCommand("delete from category where id = @id", coon);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            coon.Close();
        }
        public static void UpdateFromCategory(CategoryModel model)
        {
            int id = model.id;
            String libelle = model.libelle;
            MySqlConnection coon = dbcoon();
            coon.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE category SET libelle = @libelle WHERE id = @id",coon);
            cmd.Parameters.AddWithValue("@libelle", libelle);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            coon.Close();

        }
        public static CategoryModel GetOneLibelle(int id)
        {
            MySqlConnection coon = dbcoon();
            coon.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM category WHERE id = @id", coon);
            cmd.Parameters.AddWithValue("@id", id);

            MySqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                CategoryModel model = new CategoryModel(rd.GetInt32("id"), rd.GetString("libelle"));
                return model;
            }
            else
            {
                return null;
            }
        }
    }
}
