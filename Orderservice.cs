using System;
using System.Collections.Generic;
using System.Text;

namespace Minahil_project_2
{
    internal class OrderService
    {
        private OrderRepo _repo = new OrderRepo();
        private MenuItemService _menuService = new MenuItemService();

        public OrderService()
        {

        }

        public List<OrderModel> GetAllOrders()
        {
            return _repo.GetOrdersFromDb();
        }


        public OrderModel PlaceOrder(int itemId, int quantity)
        {
            MenuItemModel item = _menuService.SearchById(itemId);
            if (item == null)
            {
                return null;
            }

            int orderId = _repo.GetOrdersFromDb().Count + 1;
            float totalBill = item.Getprice() * quantity;

            OrderModel order = new OrderModel(orderId, item.GetName(), quantity, totalBill);
            _repo.SaveInDb(order);
            return order;
        }

        public float GetTotalSales()
        {
            float total = 0;
            foreach (OrderModel order in _repo.GetOrdersFromDb())
            {
                total = total + order.GettotalBill();
            }
            return total;
        }

        // ---------- NEW (used by Form1) ----------

        public int GetNextOrderId()
        {
            int max = 0;
            foreach (OrderModel order in _repo.GetOrdersFromDb())
            {
                if (order.GetorderId() > max)
                {
                    max = order.GetorderId();
                }
            }
            return max + 1;
        }

        public void SaveOrderLine(int orderId, string itemName, int quantity, float totalBill)
        {
            OrderModel order = new OrderModel(orderId, itemName, quantity, totalBill);
            _repo.SaveInDb(order);
        }
    }
}