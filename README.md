# D&H Galaxy Tech - E-Commerce Website

## ?? Overview

D&H Galaxy Tech is a modern, full-featured e-commerce website for selling technology products. Built with ASP.NET MVC 5 and .NET Framework 4.7.2, the site features a sleek "Galaxy Tech" design theme with a dark mode interface and gradient accents.

## ?? Design Features

### Galaxy Tech Theme
- **Color Scheme**: 
  - Primary: #4f46e5 (Indigo)
  - Secondary: #d946ef (Pink)
  - Accent: #22d3ee (Cyan)
  - Background: #000000 (Black)

- **Typography**: Space Grotesk font family for modern look
- **Icons**: Google Material Symbols for consistent UI
- **Styling**: Tailwind CSS for responsive design

## ??? Database Schema

The project uses SQL Server with the following main tables:

```sql
-- Users
CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(50) DEFAULT 'Customer',
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Categories
CREATE TABLE Categories (
    CategoryId INT IDENTITY PRIMARY KEY,
    CategoryName NVARCHAR(100),
    Description NVARCHAR(255)
);

-- Products
CREATE TABLE Products (
    ProductId INT IDENTITY PRIMARY KEY,
    CategoryId INT,
    ProductName NVARCHAR(200),
    Description NVARCHAR(MAX),
    Price FLOAT,
    Stock INT,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- Product Images
CREATE TABLE ProductImages (
    ImageId INT IDENTITY PRIMARY KEY,
    ProductId INT,
    ImageUrl NVARCHAR(255),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Reviews
CREATE TABLE Reviews (
    ReviewId INT IDENTITY PRIMARY KEY,
    ProductId INT,
    UserId INT,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(500),
    ReviewDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Orders
CREATE TABLE Orders (
    OrderId INT IDENTITY PRIMARY KEY,
    UserId INT,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount FLOAT,
    Status NVARCHAR(50),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Order Items
CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY PRIMARY KEY,
    OrderId INT,
    ProductId INT,
    Quantity INT,
    Price FLOAT,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Shopping Cart
CREATE TABLE ShoppingCart (
    CartId INT IDENTITY PRIMARY KEY,
    UserId INT,
    ProductId INT,
    Quantity INT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Payments
CREATE TABLE Payments (
    PaymentId INT IDENTITY PRIMARY KEY,
    OrderId INT,
    PaymentMethod NVARCHAR(50),
    Amount FLOAT,
    PaymentDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
);

-- Stored Procedure: Search Products
CREATE PROCEDURE SearchProducts
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Products
    WHERE ProductName LIKE '%' + @Keyword + '%'
       OR Description LIKE '%' + @Keyword + '%';
END;
```

## ?? Project Structure

```
WebApp1/
??? Models/
?   ??? Product.cs          - Product entity
?   ??? User.cs             - User entity
?   ??? Category.cs         - Category entity
?   ??? Order.cs            - Order and OrderItem entities
?   ??? Review.cs           - Review entity
?   ??? CartItem.cs         - Shopping cart item
?   ??? DatabaseHelper.cs   - Database access layer
??? Controllers/
?   ??? HomeController.cs   - Main controller with product, cart, order actions
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml           - Homepage with featured products
?   ?   ??? Products.cshtml        - Product listing with filters
?   ?   ??? ProductDetail.cshtml   - Individual product detail page
?   ?   ??? Cart.cshtml            - Shopping cart
?   ?   ??? Checkout.cshtml        - Checkout process
?   ?   ??? Account.cshtml         - User account page
?   ?   ??? Orders.cshtml          - Order history
?   ?   ??? About.cshtml           - About D&H page
?   ?   ??? Contact.cshtml         - Contact page
??? App_Start/
?   ??? RouteConfig.cs      - URL routing configuration
?   ??? BundleConfig.cs     - CSS/JS bundling
?   ??? FilterConfig.cs     - Global filters
??? Database/
?   ??? DatabaseSchema.sql  - Database creation script
??? Web.config              - Configuration file
??? packages.config         - NuGet dependencies
```

## ?? Pages & Features

### Homepage (Index)
- Hero banner with call-to-action
- Featured products grid
- Product category carousel
- Customer testimonials
- Newsletter signup

### Product Listing (Products)
- Grid view of products
- Category sidebar filter
- Price range filter
- Search functionality
- Product quick add to cart

### Product Detail
- Full product information
- High-resolution product image
- Customer reviews
- Stock status
- Add to cart with quantity selector
- Related products (future feature)

### Shopping Cart
- View all cart items
- Modify quantities
- Remove items
- Cart subtotal with shipping
- Proceed to checkout

### Checkout
- Billing information form
- Shipping address form
- Payment method selection
- Order summary
- Order confirmation

### Account Management
- User profile editing
- Address management
- Order history
- Wishlist management (future)
- Settings

### About Page
- Company information
- Mission and vision
- Team members
- Company values

### Contact Page
- Contact form
- Business hours
- Location information
- Social media links
- Quick response guarantee

## ?? Key Controllers & Actions

### HomeController

```csharp
- Index()              // Homepage
- Products()           // Product listing with filters
- ProductDetail()      // Individual product details
- Cart()               // Shopping cart view
- Checkout()           // Checkout page
- Categories()         // Category listing
- Account()            // User account page
- Orders()             // Order history
- Search()             // Search functionality
```

## ?? Sample Data

The application comes with 8 sample technology products:

1. **Quantum Console X** - Gaming Console - 12.5Mþ
2. **Aura Buds Pro** - Wireless Earbuds - 6.25Mþ
3. **Nova Phone 15** - Flagship Smartphone - 25Mþ
4. **NebulaBook Pro** - Gaming Laptop - 45Mþ
5. **Chronos Watch** - Smartwatch - 8.75Mþ
6. **Orion 4K Drone** - Professional Drone - 18Mþ
7. **Visor VR 2** - VR Headset - 15Mþ
8. **Sphere Smart Speaker** - AI Speaker - 4.5Mþ

Product categories include:
- Ði?n tho?i (Smartphones)
- Máy tính & Laptop
- Thi?t b? Âm thanh (Audio)
- Ð?ng h? thông minh (Smartwatches)
- Gaming Gear
- Máy ?nh & Drone
- Nhà thông minh (Smart Home)
- Ph? ki?n công ngh? (Accessories)

## ?? Responsive Design

All pages are fully responsive using Tailwind CSS:
- **Mobile**: 375px and up
- **Tablet**: 768px and up (md)
- **Desktop**: 1024px and up (lg)

## ?? Future Enhancements

- [ ] User authentication & registration
- [ ] Real database integration
- [ ] Payment gateway integration (Momo, ZaloPay)
- [ ] Email notifications
- [ ] Admin dashboard
- [ ] Product reviews & ratings
- [ ] Wishlist functionality
- [ ] Inventory management
- [ ] Analytics & reporting
- [ ] Multi-language support (EN/VI)

## ??? Technologies Used

- **Framework**: ASP.NET MVC 5
- **.NET Version**: 4.7.2
- **Database**: SQL Server 2019+
- **Frontend**: HTML5, CSS3 (Tailwind CSS)
- **JavaScript**: Vanilla JS with Material Icons
- **ORM**: ADO.NET (custom DatabaseHelper)

## ?? Installation & Setup

1. **Database Setup**
   - Create SQL Server database
   - Run DatabaseSchema.sql script
   - Update connection string in DatabaseHelper.cs

2. **Configure Connection String**
   ```csharp
   private string _connectionString = "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
   ```

3. **Build & Run**
   - Open project in Visual Studio
   - Build solution (Ctrl+Shift+B)
   - Start debugging (F5)
   - Navigate to http://localhost:port

## ?? Contact & Support

**D&H Galaxy Tech**
- Email: support@dh.vn
- Phone: 0123-456-789
- Address: 123 Ðý?ng Công ngh?, Hà N?i

## ?? License

© 2024 D&H Galaxy Tech. All rights reserved.

---

**Note**: This is a sample project demonstrating e-commerce website structure and Galaxy Tech theme design. Product images and prices are for demonstration purposes only.
