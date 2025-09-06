using AI.CRM.Domain.Members;
using AI.CRM.Domain.Orders.DomainEvents;
using AI.CRM.Domain.Orders.Exceptions;
using AI.CRM.Domain.Orders.Policies;

namespace AI.CRM.Domain.Orders
{
    public class Order : Entity
    {
        public OrderId OrderId { get; private set; }
        public ShippingAddress ShippingAddress { get; private set; }
        public MemberId MemberId { get; private set; }

        public DateTime OrderDate { get; private set; }

        private readonly List<OrderItem> _orderItems;
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

        public Money TotalAmount { get; internal set; } = new Money(0);
        public Discount Discount { get; internal set; }
        private Order()
        {

        }

        public static Order Create(
            MemberId MemberId,
            ShippingAddress shippingAddress,
            DateTime orderDate)
        {
            return new Order(MemberId, shippingAddress, orderDate);
        }



        private Order(MemberId MemberId, ShippingAddress shippingAddress, DateTime orderDate)
        {
            MemberId = MemberId;
            OrderId = new OrderId(Guid.NewGuid());
            ShippingAddress = shippingAddress;
            OrderDate = orderDate;

            _orderItems = new List<OrderItem>();

            AddDomainEvent(new OrderCreatedDomainEvent(this.OrderId.Value, this.MemberId.Value));
        }
        private decimal ApplyDiscount()
        {
            var discount = new AmountBasedDiscountPolicy().CalculateDiscount(_orderItems);
            return discount;
        }

        public void AddOrderItem(long productId, string productName, decimal price, string currency, uint quantity = 1)
        {
            if (quantity > OrderConstants.Order.MaxQuantity)
            {
                throw new MaximumQuantityExceededDomainException();
            }

            var orderItem = OrderItem.Create(this.OrderId, productId, productName, price, currency, quantity);
            _orderItems.Add(orderItem);
            CalculateTotalAmount();
        }
        private Money CalculateTotalAmount()
        {
            var discount = ApplyDiscount();
            var orderAmount = _orderItems.Sum(x => x.Quantity * x.Price.Amount);

            if (discount > 0)
            {
                var discountAmount = orderAmount * discount;
                Discount = new Discount(discountAmount, DiscountType.OrderBasedAmount);
                TotalAmount = new Money(orderAmount - discountAmount);
                return TotalAmount;
            }
            else
            {
                TotalAmount = new Money(orderAmount);
                return TotalAmount;
            }
        }
    }
}
