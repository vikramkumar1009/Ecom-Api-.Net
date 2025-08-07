namespace DapperDemoApi.Modeldto
{
    public class ProductDto
    {
        public string productName { get; set; }
        public string productDescription { get; set; }
        public decimal productPrice { get; set; }
        public int productQuantity { get; set; }
        public IFormFile productImage { get; set; }
        public int categoryId { get; set; }
    }
}
