using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Enums
{
    public enum Permission
    {
        // Admin
        CreateProduct = 1,
        UpdateProduct = 2,
        UpdateStock = 3,
        SoftDeleteProduct = 4,
        ReadCategories = 5,
        CreateCategory = 6,
        UpdateCategory = 7,
        ReadAllOrders = 8,
        UpdateOrderStatus = 9,

        // Customer
        BrowseProducts = 10,
        ReadOwnCart = 11,
        AddToCart = 12,
        UpdateCartItem = 13,
        RemoveFromCart = 14,
        CreateOrder = 15,
        ReadOwnOrders = 16,
        ReadOwnOrderDetail = 17

    }
}
