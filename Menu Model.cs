using System;
using System.Collections.Generic;
using System.Text;

namespace Minahil_project_2
{
    internal class MenuItemModel
    {
        private int id;
        private string name;
        private string category;
        private float price;

        public MenuItemModel(int id, string name, string category, float price)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.price = price;
        }
        public MenuItemModel()
        {

        }
        public void Setid(int id)
        {
            this.id = id;
        }
        public int Getid()
        {
            return this.id;
        }
        public void Setname(string name)
        {
            this.name = name;
        }
        public string GetName()
        {
            return this.name;
        }
        public void Setcategory(string category)
        {
            this.category = category;
        }
        public string Getcategory()
        {
            return this.category;
        }
        public void Setprice(float price)
        {
            this.price = price;
        }
        public float Getprice()
        {
            return this.price;
        }
        public override string ToString()
        {
            return $"{id},{name},{category},{price}";
        }
        internal class employee
        {
            private int age;
            private int id;
            private string name;
            public employee(int age, int id, string name)
            {
                this.id = id;
                this.age = age;
                this.name = name;
            }
        }
    }
}
