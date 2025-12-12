using System;
using System.Threading.Tasks;

namespace AWE.BLL.Interfaces
{
    public interface IReportService
    {
        Task<decimal> GetTotalSalesAsync(DateTime from, DateTime to);
        Task<int> GetOrdersCountAsync(DateTime from, DateTime to);
    }
}
