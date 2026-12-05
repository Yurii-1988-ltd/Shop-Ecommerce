using MongoDB.Driver;

namespace Ecommerce.Order.Modules.Infrastructure.Database
{
    internal sealed class OrderDatabase : IOrderDatabase
    {
        public IMongoCollection<Domain.Entities.Order> Orders { get; }

        public OrderDatabase([FromKeyedServices("order")]IMongoContext context)
        {
            Orders = context.GetCollection<Domain.Entities.Order>("orders");
            
        }
    }
}
