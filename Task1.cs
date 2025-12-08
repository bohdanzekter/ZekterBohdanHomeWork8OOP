namespace SolidPrinciples
{
    namespace SingleResponsibilityPrinciple
    {
        class Item
        {
        }
        class Order
        {
            private List<Item> itemList;
            internal List<Item> ItemList
            {
                get
                {
                    return itemList;
                }
                set
                {
                    itemList = value;
                }
            }
            public void CalculateTotalSum() {/*...*/}
            public void GetItems() {/*...*/}
            public void GetItemCount() {/*...*/}
            public void AddItem(Item item) {/*...*/}
            public void DeleteItem(Item item) {/*...*/}
            public void PrintOrder() {/*...*/}
            public void ShowOrder() {/*...*/}
            public void Load() {/*...*/}
            public void Save() {/*...*/}
            public void Update() {/*...*/}
            public void Delete() {/*...*/}
        }

    }

    namespace SingleResponsibilityPrincipleFixed
    {
        class Item
        {
        }

        // Модель замовлення (відповідає ТІЛЬКИ за логіку самого замовлення)
        class Order
        {
            private List<Item> itemList = new List<Item>();

            public IReadOnlyList<Item> Items => itemList; // Надаємо лише доступ для читання

            public void AddItem(Item item)
            {
            }

            public void DeleteItem(Item item)
            {
                itemList.Remove(item);
            }

            public void CalculateTotalSum()
            {
            }

            public void GetItemCount()
            {
            }
        }

        //Клас для роботи з даними (Repository Pattern)
        class OrderRepository
        {
            public void Load(int orderId) {/*...*/ }
            public void Save(Order order) { /*...*/ }
            public void Update(Order order) { /*...*/ }
            public void Delete(int orderId) { /*...*/ }
        }

        //Клас для відображення (View / Printer)
        class OrderPrinter
        {
            public void PrintOrder(Order order) {/*...*/}

            public void ShowOrder(Order order) {/*...*/}
        }
    }
}

