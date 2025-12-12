using AWE.Domain.Entities;
using System.Threading.Tasks;

namespace AWE.BLL.Interfaces
{
    public interface IShipmentService
    {
        Task<Shipment> CreateShipmentAsync(int orderId, string carrier, string trackingNumber);
    }
}
