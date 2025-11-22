/*
 * D&H Galaxy Tech - Configuration Guide
 * 
 * This file contains important setup instructions and configuration details.
 */

// ============================================
// DATABASE CONNECTION SETUP
// ============================================

/*
  Update the connection string in Models/DatabaseHelper.cs:
  
  Location: DatabaseHelper.cs, line ~15
  
  private string _connectionString = 
    "Server=YOUR_SERVER_NAME\\SQLEXPRESS;" +
    "Database=YOUR_DATABASE_NAME;" +
    "User Id=YOUR_USERNAME;" +
    "Password=YOUR_PASSWORD;";
  
  Example:
  private string _connectionString = 
    "Server=localhost\\SQLEXPRESS;" +
    "Database=DH_TechShop;" +
    "User Id=sa;" +
    "Password=yourpassword;";
*/

// ============================================
// THEME CUSTOMIZATION
// ============================================

/*
  Galaxy Theme Colors (Edit in Views):
  
  Primary Color:     #4f46e5 (Indigo) - Main actions and highlights
  Secondary Color:   #d946ef (Pink) - Accents and badges
  Accent Color:      #22d3ee (Cyan) - Interactive elements
  Background Dark:   #000000 (Black) - Main background
  Background Light:  #f6f6f8 (Gray) - Alternative background
  
  To change colors globally, update these values in:
  - galaxy-styles.css (:root section)
  - All View files (style tags :root section)
  
  CSS Variables:
  var(--primary)
  var(--secondary)
  var(--accent)
  var(--background-dark)
  var(--background-light)
*/

// ============================================
// PRODUCT CATEGORIES
// ============================================

/*
  Default Categories (8 categories):
  
  1. Ði?n tho?i thông minh (Smartphones)
  2. Máy tính & Laptop
  3. Thi?t b? Âm thanh (Audio Devices)
  4. Ð?ng h? thông minh (Smartwatches)
  5. Gaming Gear
  6. Máy ?nh & Drone
  7. Nhà thông minh (Smart Home)
  8. Ph? ki?n công ngh? (Tech Accessories)
  
  Add more categories in Database using:
  INSERT INTO Categories (CategoryName, Description)
  VALUES ('New Category', 'Description');
*/

// ============================================
// SAMPLE PRODUCTS
// ============================================

/*
  8 Sample Products (Pre-loaded in HomeController):
  
  1. Quantum Console X - 12,500,000þ - Gaming
  2. Aura Buds Pro - 6,250,000þ - Audio
  3. Nova Phone 15 - 25,000,000þ - Smartphone
  4. NebulaBook Pro - 45,000,000þ - Laptop
  5. Chronos Watch - 8,750,000þ - Smartwatch
  6. Orion 4K Drone - 18,000,000þ - Camera/Drone
  7. Visor VR 2 - 15,000,000þ - Gaming
  8. Sphere Smart Speaker - 4,500,000þ - Smart Home
  
  To add real database products:
  INSERT INTO Products (CategoryId, ProductName, Description, Price, Stock, CreatedDate)
  VALUES (1, 'Product Name', 'Description', 25000000, 50, GETDATE());
*/

// ============================================
// ROUTING CONFIGURATION
// ============================================

/*
  URL Routes (App_Start/RouteConfig.cs):
  
  Home Page:        /
  Products:         /Home/Products
  Product Detail:   /Home/ProductDetail/{id}
  Shopping Cart:    /Home/Cart
  Checkout:         /Home/Checkout
  Search:           /Home/Search?q=keyword
  Account:          /Home/Account
  Orders:           /Home/Orders
  About:            /Home/About
  Contact:          /Home/Contact
*/

// ============================================
// RESPONSIVE BREAKPOINTS
// ============================================

/*
  Mobile First Design:
  
  sm: 640px   - Small devices (tablets)
  md: 768px   - Medium devices (tablets/laptops)
  lg: 1024px  - Large devices (desktops)
  xl: 1280px  - Extra large devices
  2xl: 1536px - Ultra wide screens
  
  Used in Tailwind CSS: md:grid-cols-2, lg:grid-cols-4, etc.
*/

// ============================================
// PAYMENT METHODS (Future Implementation)
// ============================================

/*
  Supported Payment Methods:
  
  1. Bank Transfer (Chuy?n kho?n ngân hàng)
  2. Digital Wallets (Momo, ZaloPay, AirPay)
  3. Cash on Delivery (Thanh toán khi nh?n hàng)
  4. Credit/Debit Card (Future)
  
  To integrate payment gateway:
  - Implement IPaymentProvider interface
  - Add to CheckoutController
  - Update Checkout.cshtml payment options
*/

// ============================================
// EMAIL CONFIGURATION (Future)
// ============================================

/*
  For Order Confirmations & Notifications:
  
  SMTP Configuration needed:
  - Server: your-smtp-server
  - Port: 587 or 465
  - Username: your-email
  - Password: your-password
  
  Email Templates:
  - Order Confirmation
  - Shipping Update
  - Delivery Notification
  - Customer Support Response
*/

// ============================================
// SECURITY CONSIDERATIONS
// ============================================

/*
  Important Security Notes:
  
  1. User Authentication:
     - Implement ASP.NET Identity
     - Use BCrypt for password hashing
     - Add two-factor authentication
  
  2. Data Protection:
     - Encrypt sensitive data in database
     - Use HTTPS for all connections
     - Validate all user inputs
  
  3. Database Security:
     - Use parameterized queries (already implemented)
     - Implement role-based access control
     - Regular security audits
  
  4. Payment Security:
     - Never store full card numbers
     - PCI DSS compliance required
     - Use established payment providers
*/

// ============================================
// PERFORMANCE OPTIMIZATION
// ============================================

/*
  Optimization Tips:
  
  1. Caching:
     - Implement output caching for category lists
     - Cache frequently accessed products
     - Use Redis for distributed caching
  
  2. Database:
     - Add indexes on commonly searched columns
     - Use pagination for large result sets
     - Optimize stored procedures
  
  3. Frontend:
     - Lazy load product images
     - Minify CSS and JavaScript
     - Enable gzip compression
     - Use CDN for static assets
  
  4. API Optimization:
     - Return only needed fields
     - Implement API rate limiting
     - Use async/await for database calls
*/

// ============================================
// LOGGING & MONITORING
// ============================================

/*
  Recommended Logging:
  
  1. Application Logs:
     - Use NLog or Serilog
     - Log database errors
     - Log user actions for audit trail
  
  2. Error Tracking:
     - Implement Application Insights
     - Monitor page performance
     - Track conversion metrics
  
  3. Analytics:
     - Google Analytics integration
     - Product view tracking
     - Purchase funnel analysis
*/

// ============================================
// DEPLOYMENT
// ============================================

/*
  Deployment Steps:
  
  1. Pre-deployment:
     - Update appsettings for production
     - Set up SSL certificate
     - Configure database backups
  
  2. Hosting Options:
     - Azure App Service
     - IIS on Windows Server
     - Docker container
     - AWS EC2
  
  3. Post-deployment:
     - Run database migrations
     - Test all critical paths
     - Set up monitoring alerts
     - Configure automatic backups
*/

// ============================================
// USEFUL LINKS & RESOURCES
// ============================================

/*
  Official Documentation:
  - ASP.NET MVC: https://docs.microsoft.com/en-us/aspnet/mvc/
  - Tailwind CSS: https://tailwindcss.com/docs
  - SQL Server: https://docs.microsoft.com/en-us/sql/
  
  Design Tools:
  - Figma: https://figma.com
  - Adobe XD: https://xd.adobe.com
  
  Payment Gateways:
  - Stripe: https://stripe.com
  - PayPal: https://paypal.com
  - Momo Vietnam: https://momo.vn
  
  Hosting:
  - Azure: https://azure.microsoft.com
  - AWS: https://aws.amazon.com
  - DigitalOcean: https://digitalocean.com
*/

// ============================================
// SUPPORT & CONTACT
// ============================================

/*
  D&H Galaxy Tech Support:
  
  Email: support@dh.vn
  Phone: 0123-456-789
  Address: 123 Ðý?ng Công ngh?, Hà N?i
  
  Business Hours:
  Monday - Friday: 09:00 - 18:00
  Saturday: 09:00 - 13:00
  Sunday: Closed
*/

// ============================================
// VERSION HISTORY
// ============================================

/*
  v1.0.0 (2024-01)
  - Initial release
  - Basic product catalog
  - Shopping cart functionality
  - Order management
  - Galaxy Tech theme
  - Responsive design
  
  Planned Features:
  - User authentication
  - Real payment integration
  - Product reviews & ratings
  - Admin dashboard
  - Inventory management
  - Multi-language support
*/
