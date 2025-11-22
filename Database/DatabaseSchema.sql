✅ 1. USERS
CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(50) DEFAULT 'Customer',
    CreatedDate DATETIME DEFAULT GETDATE()
);

✅ 2. CATEGORIES
CREATE TABLE Categories (
    CategoryId INT IDENTITY PRIMARY KEY,
    CategoryName NVARCHAR(100),
    Description NVARCHAR(255)
);

✅ 3. PRODUCTS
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

✅ 4. PRODUCT IMAGES
CREATE TABLE ProductImages (
    ImageId INT IDENTITY PRIMARY KEY,
    ProductId INT,
    ImageUrl NVARCHAR(255),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

✅ 5. TAGS
CREATE TABLE Tags (
    TagId INT IDENTITY PRIMARY KEY,
    TagName NVARCHAR(100)
);

✅ 6. ORDERS
CREATE TABLE Orders (
    OrderId INT IDENTITY PRIMARY KEY,
    UserId INT,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount FLOAT,
    Status NVARCHAR(50),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

✅ 7. ORDER ITEMS
CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY PRIMARY KEY,
    OrderId INT,
    ProductId INT,
    Quantity INT,
    Price FLOAT,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

✅ 8. REVIEWS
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

✅ 9. SHOPPING CART
CREATE TABLE ShoppingCart (
    CartId INT IDENTITY PRIMARY KEY,
    UserId INT,
    ProductId INT,
    Quantity INT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

✅ 10. PAYMENTS
CREATE TABLE Payments (
    PaymentId INT IDENTITY PRIMARY KEY,
    OrderId INT,
    PaymentMethod NVARCHAR(50),
    Amount FLOAT,
    PaymentDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
);

⭐ 11. STORED PROCEDURE TÌM KIẾM SẢN PHẨM
CREATE PROCEDURE SearchProducts
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Products
    WHERE ProductName LIKE '%' + @Keyword + '%'
       OR Description LIKE '%' + @Keyword + '%';
END;