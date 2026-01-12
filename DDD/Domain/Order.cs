namespace DDD.Domain
{
    public class Order
    {
        public Guid Id { get; private set; }
        public List<string> Items { get; private set; } = new(); // Упростим до строк для скорости
        public bool IsConfirmed { get; private set; }

        public Order()
        {
            Id = Guid.NewGuid();
        }

        // Бизнес-действие: Добавить товар
        public void AddItem(string item)
        {
            if (IsConfirmed)
                throw new InvalidOperationException("Нельзя менять подтвержденный заказ!");

            Items.Add(item);
        }

        // Бизнес-действие: Подтвердить заказ
        public void Confirm()
        {
            if (Items.Count == 0)
                throw new InvalidOperationException("Пустой заказ нельзя подтвердить!");

            IsConfirmed = true;
        }
    }
}
