using System;
using System.Collections.Generic;
using System.Text;

namespace Minahil_project_2
{
    internal class OrderModel
    {
        private int orderId;
        private string itemName;
        private int quantity;
        private float totalBill;

        public OrderModel(int orderId, string itemName, int quantity, float totalBill)
        {
            this.orderId = orderId;
            this.itemName = itemName;
            this.quantity = quantity;
            this.totalBill = totalBill;
        }
        public OrderModel()
        {

        }
        public void SetorderId(int orderId)
        {
            this.orderId = orderId;
        }
        public int GetorderId()
        {
            return this.orderId;
        }
        public void SetitemName(string itemName)
        {
            this.itemName = itemName;
        }
        public string GetitemName()
        {
            return this.itemName;
        }
        public void Setquantity(int quantity)
        {
            this.quantity = quantity;
        }
        public int Getquantity()
        {
            return this.quantity;
        }
        public void SettotalBill(float totalBill)
        {
            this.totalBill = totalBill;
        }
        public float GettotalBill()
        {
            return this.totalBill;
        }
        public override string ToString()
        {
            return $"{orderId},{itemName},{quantity},{totalBill}";
        }
    }
}