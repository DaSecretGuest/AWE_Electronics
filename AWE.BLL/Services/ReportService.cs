using AWE.BLL.Interfaces;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using AWE.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AWE.BLL.Services
{
    public class ReportService : IReportService
    {
        private readonly IOrderRepository _orderRepo;
        public ReportService(IOrderRepository orderRepo) => _orderRepo = orderRepo;

        // Example: total sales between dates
        public async Task<decimal> GetTotalSalesAsync(DateTime from, DateTime to)
        {
            var all = await _orderRepo.GetAllAsync();
            return all
                .Where(o => o.OrderDate >= from && o.OrderDate <= to && o.Status != OrderStatus.Cancelled)
                .Sum(o => o.Total);
        }

        // Example: orders count
        public async Task<int> GetOrdersCountAsync(DateTime from, DateTime to)
        {
            var all = await _orderRepo.GetAllAsync();
            return all.Count(o => o.OrderDate >= from && o.OrderDate <= to);
        }
    }
}
