namespace NorthBliss.API.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal SellingPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
    }

    public class CategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
