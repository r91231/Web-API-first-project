using System;
using System.Collections.Generic;
using System.Text;
using Entities;
namespace Services
{
    public interface IOrderService
    {
        /// <summary>Saves the order, or returns null when its user or one of its products does not exist.</summary>
        Task<Order?> AddOrder(Order order);
        Task<Order> GetOrder(int id);

    }
}
