# ?? D&H Galaxy Tech - Quick Start Guide

## ? 5-Minute Setup

### Step 1: Database Configuration
1. Open `Models/DatabaseHelper.cs`
2. Update the connection string (line 15):
```csharp
private string _connectionString = "Server=YOUR_SERVER\\SQLEXPRESS;Database=YOUR_DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;";
```

### Step 2: Create Database
1. Open SQL Server Management Studio
2. Run the script from `Database/DatabaseSchema.sql`
3. Insert sample data (optional)

### Step 3: Build & Run
1. Open Visual Studio
2. Press `Ctrl+Shift+B` to build
3. Press `F5` to start debugging
4. Navigate to `http://localhost:PORT`

---

## ?? Website Pages Overview

| Page | URL | Features |
|------|-----|----------|
| **Home** | `/` | Featured products, categories, testimonials |
| **Products** | `/Home/Products` | Product listing, filters, search |
| **Product Detail** | `/Home/ProductDetail/{id}` | Product info, reviews, add to cart |
| **Cart** | `/Home/Cart` | View items, modify quantities, checkout |
| **Checkout** | `/Home/Checkout` | Billing, shipping, payment method |
| **Orders** | `/Home/Orders` | Order history and status |
| **Account** | `/Home/Account` | User profile, preferences |
| **About** | `/Home/About` | Company info, team, values |
| **Contact** | `/Home/Contact` | Contact form, business info |

---

## ?? Theme Customization

### Colors
Located in every `.cshtml` file, in the `<style>` tag:

```css
:root {
    --primary: #4f46e5;      /* Change main color */
    --secondary: #d946ef;    /* Change accent 1 */
    --accent: #22d3ee;       /* Change accent 2 */
    --background-dark: #000000;
}
```

### Fonts
Change in any view's `<head>`:
```html
<link href="https://fonts.googleapis.com/css2?family=Space+Grotesk:wght@300..700&display=swap" rel="stylesheet"/>
```

### Logo
Update the SVG in header (all views):
```html
<a class="flex items-center gap-2 text-white" href="@Url.Action("Index", "Home")">
    <!-- Replace SVG here -->
    <span class="text-2xl font-bold tracking-wider galaxy-gradient-text">D&H</span>
</a>
```

---

## ??? Sample Products

The app includes 8 demo products:

```
? Quantum Console X (12.5Mþ)
? Aura Buds Pro (6.25Mþ)
? Nova Phone 15 (25Mþ)
? NebulaBook Pro (45Mþ)
? Chronos Watch (8.75Mþ)
? Orion 4K Drone (18Mþ)
? Visor VR 2 (15Mþ)
? Sphere Smart Speaker (4.5Mþ)
```

To add real products, insert into database:
```sql
INSERT INTO Products (CategoryId, ProductName, Description, Price, Stock, CreatedDate)
VALUES (1, 'Your Product', 'Description', 15000000, 50, GETDATE());
```

---

## ?? Project Structure Quick Reference

```
?? WebApp1
??? ?? Models/
?   ??? Product.cs
?   ??? Category.cs
?   ??? Order.cs
?   ??? User.cs
?   ??? Review.cs
?   ??? CartItem.cs
?   ??? DatabaseHelper.cs
??? ?? Controllers/
?   ??? HomeController.cs
??? ?? Views/Home/
?   ??? Index.cshtml
?   ??? Products.cshtml
?   ??? ProductDetail.cshtml
?   ??? Cart.cshtml
?   ??? Checkout.cshtml
?   ??? Account.cshtml
?   ??? Orders.cshtml
?   ??? About.cshtml
?   ??? Contact.cshtml
??? ?? Database/
?   ??? DatabaseSchema.sql
??? ?? Content/
    ??? galaxy-styles.css
```

---

## ?? Responsive Design Breakpoints

```
Mobile:  < 640px   - Single column layouts
Tablet:  640-1024  - 2-3 column grids
Desktop: > 1024px  - 4+ column grids
```

All views use Tailwind CSS responsive classes:
- `md:grid-cols-2` - 2 columns on medium screens
- `lg:grid-cols-4` - 4 columns on large screens
- `hidden md:flex` - Hidden on mobile, visible on tablet+

---

## ?? Key Controller Methods

### HomeController
```csharp
// Display home page with featured products
public ActionResult Index()

// Show all products with filters
public ActionResult Products(int? categoryId, string search)

// Show single product details
public ActionResult ProductDetail(int id)

// Display shopping cart
public ActionResult Cart()

// Show checkout form
public ActionResult Checkout()

// Search products
[HttpPost]
public ActionResult Search(string q)

// Show order history
public ActionResult Orders()

// Show user account
public ActionResult Account()
```

---

## ?? Database Tables

| Table | Purpose |
|-------|---------|
| Users | Customer accounts |
| Categories | Product categories |
| Products | Product listings |
| ProductImages | Product photos |
| Reviews | Product reviews/ratings |
| Orders | Customer orders |
| OrderItems | Items in orders |
| ShoppingCart | Active cart items |
| Payments | Payment records |

---

## ?? Next Steps

### Phase 1: Basic Setup (Done ?)
- ? Database schema
- ? Product catalog
- ? Shopping cart
- ? Responsive design

### Phase 2: Authentication
- [ ] User registration
- [ ] Login/logout
- [ ] Password reset
- [ ] Email verification

### Phase 3: Payments
- [ ] Integration with payment gateway
- [ ] Order confirmation emails
- [ ] Invoice generation
- [ ] Refund management

### Phase 4: Advanced Features
- [ ] Admin dashboard
- [ ] Inventory management
- [ ] Analytics & reporting
- [ ] Recommendation engine

---

## ?? Troubleshooting

### Database Connection Error
```
Error: Cannot connect to database
Solution: 
1. Check connection string in DatabaseHelper.cs
2. Verify SQL Server is running
3. Check username/password credentials
4. Ensure database exists
```

### Page Not Found (404)
```
Error: The resource cannot be found
Solution:
1. Check URL routing in RouteConfig.cs
2. Verify controller action exists
3. Check view file location
4. Rebuild solution
```

### Styling Issues
```
Error: Tailwind CSS not working
Solution:
1. Clear browser cache (Ctrl+Shift+Delete)
2. Hard refresh (Ctrl+Shift+R)
3. Verify script tag in <head>
4. Check internet connection for CDN
```

---

## ?? Tips & Tricks

1. **Caching**: Add `[OutputCache(Duration = 3600)]` to frequently accessed actions
2. **Async**: Use `async/await` for database queries to improve performance
3. **Validation**: Always validate user input on both client and server side
4. **Security**: Never log sensitive information like passwords or credit cards
5. **Performance**: Use `LINQ to SQL` or `Entity Framework` for cleaner code

---

## ?? Support Resources

- **Official ASP.NET MVC Docs**: https://docs.microsoft.com/aspnet/mvc
- **Tailwind CSS Docs**: https://tailwindcss.com
- **SQL Server Docs**: https://docs.microsoft.com/sql
- **Stack Overflow**: https://stackoverflow.com/questions/tagged/asp.net-mvc

---

## ?? Important Files to Modify

1. **Database Connection**: `Models/DatabaseHelper.cs` (line 15)
2. **Business Logic**: `Controllers/HomeController.cs`
3. **UI/Design**: `Views/Home/*.cshtml` files
4. **Styling**: `Content/galaxy-styles.css`
5. **Colors**: `:root` section in `<style>` tags

---

## ? Pre-Launch Checklist

- [ ] Database is set up and contains sample products
- [ ] Connection string is correct
- [ ] All pages are accessible
- [ ] Images are loading properly
- [ ] Links and forms are working
- [ ] Mobile responsive design is verified
- [ ] Build has no errors or warnings

---

**Ready to launch? You're all set! ??**

For detailed documentation, see `README.md` and `CONFIGURATION.md`
