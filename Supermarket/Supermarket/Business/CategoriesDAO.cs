using Supermarket.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Business{
    internal class CategoriesDAO{

        public static readonly Dictionary<int, Categories> CategoryList = new Dictionary<int, Categories>();

        private static int CategorySecuencial;
        public CategoriesDAO(){
            CategorySecuencial = 0;
        }

        public bool AddCategory(Categories category){
            try{
                category.Id = ++CategorySecuencial;
                CategoryList.Add((int)category.Id, category);
            }
            catch (ArgumentException){
                return false;
            }
            return true;
        }

        public bool RemoveCategory(int id){
            bool idExists = CategoryList.ContainsKey(id);
            if (idExists){
                CategoryList.Remove(id);
                return true;
            }
            return false;
        }

        public Categories GetCategory(int id){
            bool idExists = CategoryList.ContainsKey(id);
            if (idExists){
                Categories category = CategoryList[id];
                return category;
            }
            return null;
        }

        public bool UpdateCategory(int id, Categories category){
            bool idExists = CategoryList.ContainsKey(id);
            if (idExists){
                try{
                    CategoryList[id] = category;
                    return true;
                }
                catch (KeyNotFoundException){
                    return false;
                }
            }
            return false;
        }

        public static Dictionary<int, Categories> GetCategoryList(){
            return CategoryList;
        }
    }
}
