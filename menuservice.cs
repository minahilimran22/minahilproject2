using System;
using System.Collections.Generic;
using System.Text;

namespace Minahil_project_2
{
    internal class MenuItemService
    {
        private MenuItemRepo _repo = new MenuItemRepo();
        public MenuItemService()
        {

        }
        public List<MenuItemModel> GetAllData()
        {
            return _repo.GetItemsFromFile();
        }
        public bool SaveItem(MenuItemModel item)
        {
            // pehle se is ID ka item to nahi?
            if (SearchById(item.Getid()) != null)
            {
                return false;
            }
            _repo.SaveInDb(item);
            return true;
        }
        public MenuItemModel SearchById(int id)
        {
            foreach (MenuItemModel item in _repo.GetItemsFromFile())
            {
                if (item.Getid() == id)
                {
                    return item;
                }
            }
            return null;
        }
        public bool UpdatePrice(int id, float price)
        {
            List<MenuItemModel> items = _repo.GetItemsFromFile();
            foreach (MenuItemModel item in items)
            {
                if (item.Getid() == id)
                {
                    item.Setprice(price);
                    _repo.SaveAllDataIntoDb(items);
                    return true;
                }
            }
            return false;
        }
        public bool DeleteItem(int id)
        {
            List<MenuItemModel> items = _repo.GetItemsFromFile();
            int count = 0;
            foreach (MenuItemModel item in items)
            {
                if (item.Getid() == id)
                {
                    items.RemoveAt(count);
                    _repo.SaveAllDataIntoDb(items);
                    return true;
                }
                count++;
            }
            return false;
        }
    }
}