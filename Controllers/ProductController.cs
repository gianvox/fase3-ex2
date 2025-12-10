public class ProductController {
    public Product registerProduct(){

        var product = new Product {
            idProduct = 0,
            productName = "Smartphone XYZ",
            category = "Electronics",
            description = "A high-end smartphone with advanced features.",
            caracteristics = "6.5-inch display, 128GB storage, 8GB RAM",
            price = 999.99
        };

        return product;
    }
}