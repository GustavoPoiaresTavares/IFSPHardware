using IFSPStore.Domain.Base;

namespace IFSPStore.Domain.Entities
{
    public  class Product : BaseEntity<int>
    {
        public Product()
        {
            
        }
        public Product(int id, string name, decimal price, decimal quantity, DateTime purchaseDate, 
            string manufacturer, Category category) : base(id)
        {
            Name = name;
            Price = price; // preço
            Quantity = quantity; // quantidade
            PurchaseDate = purchaseDate; // data da compra
            Manufacturer = manufacturer; // fabricante
            Category = category;
        }

        public string Name { get; set; }
        public decimal Price { get; set; }

        // Fabricante do hardware (AMD, Intel, Nvidia, etc.)
        public string Manufacturer { get; set; }
        public decimal Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}