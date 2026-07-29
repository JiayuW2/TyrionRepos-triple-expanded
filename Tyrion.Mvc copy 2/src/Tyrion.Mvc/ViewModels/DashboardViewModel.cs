using System.Collections.Generic;

namespace Tyrion.Mvc.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public List<OrderViewModel> RecentOrders { get; set; }
        public int LowStockCount { get; set; }

        public DashboardViewModel()
        {
            RecentOrders = new List<OrderViewModel>();
        }
    }
}
