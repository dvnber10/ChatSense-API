using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Domain.Entities
{
    public class Cart
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items;

        private Cart() { }

        public Cart(Guid userId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
        }

        public void AddProduct(Entity product, int quantity)
        {
            _items.Add(new CartItem(product.Id, quantity, product.Price));
        }
        public void RemoveProduct(Guid productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;

            _items.Remove(item);
        }
        public decimal Total()
        {
            return _items.Sum(i => i.UnitPrice * i.Quantity);
        }

        public bool IsEmpty() => !_items.Any();

    }
}