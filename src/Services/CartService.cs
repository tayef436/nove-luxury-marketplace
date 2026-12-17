using System.Collections.Generic;
using System.Linq;
using Nove.DataAccess;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Services
{
    public class CartService
    {
        public const int MaxPerLine = 10;
        private readonly CartRepository _cart = new CartRepository();
        private readonly ProductRepository _products = new ProductRepository();

        public List<CartItem> Get(int customerId) { return _cart.GetCart(customerId); }
        public int Count(int customerId) { return _cart.Count(customerId); }

        public void Add(int customerId, int productId, int quantity)
        {
            if (quantity < 1) throw new NoveException("Quantity must be at least 1.");
            Product p = _products.GetById(productId);
            if (p == null) throw new NoveException("This product no longer exists.");
            int inCart = _cart.QuantityOf(customerId, productId);
            if (p.Stock == 0) throw new NoveException("\"" + p.Name + "\" is out of stock.");
            if (inCart + quantity > p.Stock) throw new NoveException("Only " + p.Stock + " in stock (you already have " + inCart + " in your cart).");
            if (inCart + quantity > MaxPerLine) throw new NoveException("You can order at most " + MaxPerLine + " of one product at a time.");
            _cart.AddOrIncrease(customerId, productId, quantity);
        }

        public void SetQuantity(int customerId, int productId, int quantity)
        {
            if (quantity < 1) { _cart.Remove(customerId, productId); return; }
            Product p = _products.GetById(productId);
            if (p == null) throw new NoveException("This product no longer exists.");
            if (quantity > p.Stock) throw new NoveException("Only " + p.Stock + " in stock.");
            if (quantity > MaxPerLine) throw new NoveException("You can order at most " + MaxPerLine + " of one product at a time.");
            _cart.SetQuantity(customerId, productId, quantity);
        }

        public void Remove(int customerId, int productId) { _cart.Remove(customerId, productId); }

        public static decimal Total(IEnumerable<CartItem> items) { return items.Sum(i => i.LineTotal); }
    }
}
