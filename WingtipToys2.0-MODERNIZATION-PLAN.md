# WingtipToys 2.0 - Complete Modernization Plan

## Executive Summary

This document outlines the complete rewrite of the legacy WingtipToys ASP.NET Web Forms application (.NET Framework 4.5.2) to a modern stack using .NET 8 Web API backend and React with TypeScript frontend. The new application will be created in a separate `WingtipToys2.0` folder, leaving the existing codebase untouched. This is a proof-of-concept focused on achieving feature parity with the current application.

---

## Current Application Analysis

### Technology Stack (Legacy)

- **Framework:** .NET Framework 4.5.2 (2014)
- **UI:** ASP.NET Web Forms (.aspx pages)
- **Database:** Entity Framework 6.1.1 with SQL Server
- **Authentication:** ASP.NET Identity 2.1.0 with OWIN
- **Frontend:** Bootstrap 3.0, jQuery 1.10.2
- **Error Logging:** ELMAH 1.2.2
- **Payment:** PayPal Express Checkout (NVP API)

### Current Features

#### Public Features

- Home page with featured products
- Product catalog with category filtering
- Product detail page with "Add to Cart"
- Shopping cart management (view, update quantity, remove)
- User registration and login
- External authentication (Facebook, Google, Microsoft, Twitter)
- Multi-step PayPal Express Checkout flow:
  - CheckoutStart → Redirect to PayPal
  - CheckoutReview → Return from PayPal with token
  - CheckoutComplete → Finalize payment and create order
  - CheckoutCancel → Handle cancellations
  - CheckoutError → Handle errors
- Order history for logged-in users
- About and Contact pages
- Error handling page

#### Admin Features (Role-based)

- Add product (name, description, price, category, image upload)
- Remove product by selection
- Image upload with validation (.gif, .png, .jpeg, .jpg)
- Automatic thumbnail generation

#### Data Models

- **Product:** ProductID, ProductName, Description, ImagePath, UnitPrice, CategoryID
- **Category:** CategoryID, CategoryName, Description
- **CartItem:** ItemId, CartId, Quantity, DateCreated, ProductId
- **Order:** OrderId, OrderDate, Username, FirstName, LastName, Address, City, State, PostalCode, Country, Phone, Email, PaymentTransactionId, Total
- **OrderDetail:** OrderDetailId, OrderId, Username, ProductId, Quantity, UnitPrice
- **ApplicationUser:** ASP.NET Identity user

---

## Target Architecture

### Confirmed Decisions

✅ **Modernization Approach:** Complete rewrite in separate folder  
✅ **Backend:** .NET 8 Web API with Clean Architecture  
✅ **Frontend:** React 18+ with TypeScript  
✅ **Styling:** Bootstrap 5  
✅ **Cart Storage:** LocalStorage for anonymous + database sync when logged in  
✅ **Payment:** PayPal Express Checkout (maintaining current integration)  
✅ **Database:** Entity Framework Core 8 with SQL Server (same database)  
✅ **Authentication:** ASP.NET Core Identity with JWT tokens  
✅ **Admin:** Full feature parity - Add/Remove products with image upload  
✅ **Images:** Local storage in `/Images` folder with abstraction layer  
✅ **Error Logging:** Serilog with structured logging

### Backend Stack (.NET 8)

```
WingtipToys.API          → ASP.NET Core 8 Web API
WingtipToys.Core         → Domain models, interfaces, DTOs
WingtipToys.Infrastructure → EF Core 8, repositories, external services
WingtipToys.Shared       → Common utilities, constants
```

**Key Technologies:**

- ASP.NET Core 8 Web API
- Entity Framework Core 8
- ASP.NET Core Identity
- JWT Authentication
- Serilog for logging
- Swagger/OpenAPI for documentation
- PayPal NVP API or REST SDK

### Frontend Stack (React + TypeScript)

**Core Framework:**

- React 18.3+
- TypeScript 5.3+
- Vite 5+ (build tool)

**Key Libraries:**

- React Router 6+ (routing)
- Bootstrap 5.3 + React Bootstrap (UI)
- Axios (HTTP client)
- TanStack Query (server state management)
- Zustand or Context API (client state)
- React Hook Form + Zod (forms/validation)
- React Icons (icons)
- jwt-decode (JWT handling)

---

## Project Structure

```
WingtipToys2.0/
├── backend/
│   ├── WingtipToys.sln
│   ├── src/
│   │   ├── WingtipToys.API/
│   │   │   ├── Controllers/
│   │   │   │   ├── AuthController.cs
│   │   │   │   ├── ProductsController.cs
│   │   │   │   ├── CategoriesController.cs
│   │   │   │   ├── CartController.cs
│   │   │   │   ├── OrdersController.cs
│   │   │   │   └── CheckoutController.cs
│   │   │   ├── Middleware/
│   │   │   │   ├── ExceptionHandlingMiddleware.cs
│   │   │   │   └── RequestLoggingMiddleware.cs
│   │   │   ├── Program.cs
│   │   │   ├── appsettings.json
│   │   │   ├── appsettings.Development.json
│   │   │   └── WingtipToys.API.csproj
│   │   ├── WingtipToys.Core/
│   │   │   ├── Entities/
│   │   │   │   ├── Product.cs
│   │   │   │   ├── Category.cs
│   │   │   │   ├── CartItem.cs
│   │   │   │   ├── Order.cs
│   │   │   │   ├── OrderDetail.cs
│   │   │   │   └── ApplicationUser.cs
│   │   │   ├── Interfaces/
│   │   │   │   ├── IRepository.cs
│   │   │   │   ├── IUnitOfWork.cs
│   │   │   │   ├── IProductRepository.cs
│   │   │   │   ├── IOrderRepository.cs
│   │   │   │   ├── ICartRepository.cs
│   │   │   │   └── IPayPalService.cs
│   │   │   ├── DTOs/
│   │   │   │   ├── ProductDto.cs
│   │   │   │   ├── CartDto.cs
│   │   │   │   ├── OrderDto.cs
│   │   │   │   └── AuthDto.cs
│   │   │   └── WingtipToys.Core.csproj
│   │   ├── WingtipToys.Infrastructure/
│   │   │   ├── Data/
│   │   │   │   ├── WingtipToysDbContext.cs
│   │   │   │   ├── DbInitializer.cs
│   │   │   │   └── Migrations/
│   │   │   ├── Repositories/
│   │   │   │   ├── Repository.cs
│   │   │   │   ├── UnitOfWork.cs
│   │   │   │   ├── ProductRepository.cs
│   │   │   │   ├── OrderRepository.cs
│   │   │   │   └── CartRepository.cs
│   │   │   ├── Services/
│   │   │   │   ├── PayPalService.cs
│   │   │   │   ├── ImageService.cs
│   │   │   │   └── OrderService.cs
│   │   │   └── WingtipToys.Infrastructure.csproj
│   │   └── WingtipToys.Shared/
│   │       ├── Constants/
│   │       │   └── AppConstants.cs
│   │       ├── Utilities/
│   │       │   └── ValidationHelper.cs
│   │       └── WingtipToys.Shared.csproj
│   └── tests/
│       └── WingtipToys.Tests/
│           └── WingtipToys.Tests.csproj
├── frontend/
│   ├── src/
│   │   ├── api/
│   │   │   ├── axios.ts
│   │   │   ├── authService.ts
│   │   │   ├── productService.ts
│   │   │   ├── cartService.ts
│   │   │   ├── orderService.ts
│   │   │   └── checkoutService.ts
│   │   ├── components/
│   │   │   ├── common/
│   │   │   │   ├── Loading.tsx
│   │   │   │   ├── ErrorBoundary.tsx
│   │   │   │   ├── Alert.tsx
│   │   │   │   └── ConfirmDialog.tsx
│   │   │   ├── layout/
│   │   │   │   ├── Layout.tsx
│   │   │   │   ├── Navbar.tsx
│   │   │   │   └── Footer.tsx
│   │   │   ├── product/
│   │   │   │   ├── ProductCard.tsx
│   │   │   │   ├── ProductGrid.tsx
│   │   │   │   ├── ProductDetail.tsx
│   │   │   │   ├── CategoryFilter.tsx
│   │   │   │   └── AddToCartButton.tsx
│   │   │   ├── cart/
│   │   │   │   ├── CartItem.tsx
│   │   │   │   ├── CartList.tsx
│   │   │   │   └── MiniCart.tsx
│   │   │   ├── auth/
│   │   │   │   ├── LoginForm.tsx
│   │   │   │   ├── RegisterForm.tsx
│   │   │   │   ├── ExternalAuthButtons.tsx
│   │   │   │   └── ProtectedRoute.tsx
│   │   │   └── admin/
│   │   │       ├── AddProductForm.tsx
│   │   │       ├── RemoveProductForm.tsx
│   │   │       └── ImageUpload.tsx
│   │   ├── pages/
│   │   │   ├── HomePage.tsx
│   │   │   ├── ProductListPage.tsx
│   │   │   ├── ProductDetailPage.tsx
│   │   │   ├── CartPage.tsx
│   │   │   ├── CheckoutPage.tsx
│   │   │   ├── CheckoutReviewPage.tsx
│   │   │   ├── CheckoutCompletePage.tsx
│   │   │   ├── CheckoutCancelPage.tsx
│   │   │   ├── CheckoutErrorPage.tsx
│   │   │   ├── OrderHistoryPage.tsx
│   │   │   ├── OrderDetailPage.tsx
│   │   │   ├── LoginPage.tsx
│   │   │   ├── RegisterPage.tsx
│   │   │   ├── ProfilePage.tsx
│   │   │   ├── AboutPage.tsx
│   │   │   ├── ContactPage.tsx
│   │   │   ├── NotFoundPage.tsx
│   │   │   ├── ErrorPage.tsx
│   │   │   └── admin/
│   │   │       ├── AdminDashboard.tsx
│   │   │       ├── AdminProductsPage.tsx
│   │   │       ├── AddProductPage.tsx
│   │   │       └── RemoveProductPage.tsx
│   │   ├── contexts/
│   │   │   ├── AuthContext.tsx
│   │   │   └── CartContext.tsx
│   │   ├── hooks/
│   │   │   ├── useAuth.ts
│   │   │   ├── useCart.ts
│   │   │   └── useLocalStorage.ts
│   │   ├── models/
│   │   │   ├── Product.ts
│   │   │   ├── Category.ts
│   │   │   ├── Cart.ts
│   │   │   ├── Order.ts
│   │   │   ├── User.ts
│   │   │   └── ApiResponse.ts
│   │   ├── routes/
│   │   │   └── AppRoutes.tsx
│   │   ├── utils/
│   │   │   ├── tokenStorage.ts
│   │   │   ├── formatters.ts
│   │   │   └── validators.ts
│   │   ├── styles/
│   │   │   └── global.css
│   │   ├── App.tsx
│   │   ├── main.tsx
│   │   └── vite-env.d.ts
│   ├── public/
│   │   ├── images/
│   │   └── favicon.ico
│   ├── index.html
│   ├── package.json
│   ├── tsconfig.json
│   ├── vite.config.ts
│   ├── .env.example
│   └── .gitignore
├── docs/
│   ├── SETUP.md
│   ├── API.md
│   └── MIGRATION.md
└── README.md
```

---

## API Endpoints

### Authentication

| Endpoint                        | Method | Description             | Auth |
| ------------------------------- | ------ | ----------------------- | ---- |
| `/api/auth/register`            | POST   | Register new user       | None |
| `/api/auth/login`               | POST   | Login user, return JWT  | None |
| `/api/auth/refresh`             | POST   | Refresh JWT token       | None |
| `/api/auth/logout`              | POST   | Logout user             | User |
| `/api/auth/external/{provider}` | GET    | External login redirect | None |
| `/api/auth/external-callback`   | POST   | External login callback | None |

### Products

| Endpoint                              | Method | Description                            | Auth  |
| ------------------------------------- | ------ | -------------------------------------- | ----- |
| `/api/products`                       | GET    | Get all products (pagination, filters) | None  |
| `/api/products/{id}`                  | GET    | Get product by ID                      | None  |
| `/api/products/category/{categoryId}` | GET    | Get products by category               | None  |
| `/api/products/search`                | GET    | Search products                        | None  |
| `/api/products`                       | POST   | Add new product                        | Admin |
| `/api/products/{id}`                  | PUT    | Update product                         | Admin |
| `/api/products/{id}`                  | DELETE | Delete product                         | Admin |
| `/api/products/{id}/image`            | POST   | Upload product image                   | Admin |

### Categories

| Endpoint               | Method | Description        | Auth |
| ---------------------- | ------ | ------------------ | ---- |
| `/api/categories`      | GET    | Get all categories | None |
| `/api/categories/{id}` | GET    | Get category by ID | None |

### Shopping Cart

| Endpoint                   | Method | Description           | Auth |
| -------------------------- | ------ | --------------------- | ---- |
| `/api/cart`                | GET    | Get current cart      | None |
| `/api/cart/items`          | POST   | Add item to cart      | None |
| `/api/cart/items/{itemId}` | PUT    | Update item quantity  | None |
| `/api/cart/items/{itemId}` | DELETE | Remove item from cart | None |
| `/api/cart`                | DELETE | Clear cart            | None |
| `/api/cart/total`          | GET    | Get cart total        | None |

### Orders

| Endpoint           | Method | Description              | Auth |
| ------------------ | ------ | ------------------------ | ---- |
| `/api/orders`      | POST   | Create order             | User |
| `/api/orders`      | GET    | Get user's order history | User |
| `/api/orders/{id}` | GET    | Get order details        | User |

### Checkout (PayPal)

| Endpoint                 | Method | Description                       | Auth |
| ------------------------ | ------ | --------------------------------- | ---- |
| `/api/checkout/start`    | POST   | Initiate PayPal checkout          | User |
| `/api/checkout/review`   | POST   | Get payment details from token    | User |
| `/api/checkout/complete` | POST   | Complete payment and create order | User |

---

## Implementation Timeline

### Phase 1: Backend Foundation (Days 1-3)

#### Day 1: Project Setup & Database Layer

- ✅ Create solution structure (`WingtipToys.sln`)
- ✅ Create all project layers (API, Core, Infrastructure, Shared)
- ✅ Migrate domain models (Product, Category, CartItem, Order, OrderDetail)
- ✅ Create `ApplicationUser` extending `IdentityUser`
- ✅ Create `WingtipToysDbContext` with EF Core
- ✅ Configure entity relationships using Fluent API
- ✅ Add connection string configuration
- ✅ Create database initializer/seeder
- ✅ Generate initial EF Core migration
- ✅ Test database connectivity

#### Day 2: Authentication & Repository Pattern

- ✅ Configure ASP.NET Core Identity
- ✅ Set up JWT authentication with refresh tokens
- ✅ Configure cookie authentication
- ✅ Set up role-based authorization (User, Admin)
- ✅ Create initial "canEdit" role and admin user
- ✅ Configure external authentication providers:
  - Facebook
  - Google
  - Microsoft
  - Twitter
- ✅ Implement generic repository interface (`IRepository<T>`)
- ✅ Create specific repository interfaces (Product, Order, Cart)
- ✅ Implement Unit of Work pattern
- ✅ Implement repository classes

#### Day 3: Core API Controllers

- ✅ Create `AuthController` (register, login, refresh, logout, external auth)
- ✅ Create `ProductsController` (CRUD operations, search, filter)
- ✅ Create `CategoriesController` (list, get by ID)
- ✅ Add Swagger/OpenAPI documentation
- ✅ Configure CORS for frontend
- ✅ Add global exception handling middleware
- ✅ Add request/response logging

---

### Phase 2: Backend Business Logic (Days 4-5)

#### Day 4: Shopping Cart & Orders

- ✅ Implement cart service (session/database hybrid)
- ✅ Create `CartController` (get, add, update, remove, clear)
- ✅ Implement order creation service
- ✅ Implement order history service
- ✅ Create `OrdersController` (create, list, get details)
- ✅ Add validation for cart operations
- ✅ Add validation for order creation

#### Day 5: PayPal Integration

- ✅ Create `IPayPalService` interface
- ✅ Implement PayPal Express Checkout (NVP API or REST SDK)
- ✅ Configure sandbox/production mode
- ✅ Store API credentials securely (User Secrets)
- ✅ Create `CheckoutController`:
  - Start checkout (redirect to PayPal)
  - Review payment details
  - Complete payment
  - Handle cancellation
  - Handle errors
- ✅ Implement order processing logic:
  - Validate cart
  - Store PayPal transaction ID
  - Create order and order details
  - Clear cart on success

---

### Phase 3: Frontend Foundation (Days 6-8)

#### Day 6: React Project Setup

- ✅ Initialize Vite + React + TypeScript project
- ✅ Install dependencies:
  - Bootstrap, React Bootstrap
  - React Router
  - Axios
  - TanStack Query, Zustand
  - React Hook Form, Zod
  - React Icons, jwt-decode
- ✅ Set up project structure (api, components, pages, contexts, hooks, models, routes, utils)
- ✅ Configure Axios instance with base URL
- ✅ Add request/response interceptors
- ✅ Implement JWT token attachment
- ✅ Create API service modules (auth, product, cart, order, checkout)
- ✅ Create TypeScript interfaces (Product, Category, CartItem, Order, User, etc.)
- ✅ Configure environment variables

#### Day 7: Authentication & Core Components

- ✅ Create `AuthContext` for global auth state
- ✅ Implement JWT token storage (localStorage)
- ✅ Implement automatic token refresh
- ✅ Create `LoginPage` with form validation
- ✅ Create `RegisterPage` with form validation
- ✅ Create external auth buttons (Facebook, Google, etc.)
- ✅ Create `ProtectedRoute` component
- ✅ Create `AdminRoute` component
- ✅ Create `Layout` component with navbar and footer
- ✅ Create `Navbar` with cart badge and user menu
- ✅ Create `Footer` component
- ✅ Create common components (Loading, ErrorBoundary, Alert, ConfirmDialog)
- ✅ Create form components (Input, Select, TextArea)

#### Day 8: Product Catalog & Cart

- ✅ Create `HomePage` with featured products
- ✅ Create `ProductListPage` with category filter
- ✅ Create `ProductDetailPage` with Add to Cart
- ✅ Create `CategoryFilter` component
- ✅ Create `ProductCard` component
- ✅ Create `ProductGrid` component
- ✅ Implement search functionality
- ✅ Create `CartContext` or Zustand store
- ✅ Implement LocalStorage persistence
- ✅ Implement cart sync with backend on login
- ✅ Create `CartPage` with item list
- ✅ Create `CartItem` component with quantity controls
- ✅ Create `AddToCartButton` component
- ✅ Create mini cart dropdown in navbar

---

### Phase 4: Checkout & Orders (Days 9-10)

#### Day 9: Checkout Flow

- ✅ Create `CheckoutPage` with customer info form
- ✅ Implement form validation (React Hook Form + Zod)
- ✅ Create order review section
- ✅ Integrate PayPal button
- ✅ Handle redirect to PayPal
- ✅ Create `CheckoutReviewPage` for return from PayPal
- ✅ Display PayPal payment details
- ✅ Create confirm payment button
- ✅ Create `CheckoutCompletePage` with order summary
- ✅ Create `CheckoutCancelPage` for cancellations
- ✅ Create `CheckoutErrorPage` for errors
- ✅ Implement loading states during payment
- ✅ Implement error handling and retry logic
- ✅ Clear cart on successful order

#### Day 10: Order History & User Profile

- ✅ Create `OrderHistoryPage` with order list
- ✅ Create `OrderDetailPage` with order items
- ✅ Display order status
- ✅ Format dates and currency
- ✅ Create `ProfilePage` with user information
- ✅ Create edit profile form (optional)
- ✅ Create change password form

---

### Phase 5: Admin Features (Days 11-12)

#### Day 11: Admin Panel

- ✅ Create `AdminLayout` with admin navigation
- ✅ Implement role-based access check
- ✅ Create `AdminDashboard` landing page
- ✅ Create `AdminProductsPage` with product list
- ✅ Create `AddProductPage` with form:
  - Product name
  - Description
  - Price
  - Category dropdown
  - Image upload with preview
  - Image validation (file type, size)
- ✅ Implement image upload to backend
- ✅ Display success/error notifications

#### Day 12: Admin Features Completion

- ✅ Create `RemoveProductPage` or inline delete
- ✅ Implement product selection dropdown
- ✅ Create delete confirmation dialog
- ✅ Call remove product API
- ✅ Refresh product list after deletion
- ✅ Handle thumbnail generation (backend or frontend)

---

### Phase 6: Polish & Testing (Days 13-14)

#### Day 13: UI/UX Polish

- ✅ Apply consistent Bootstrap theme
- ✅ Add custom CSS for branding
- ✅ Test responsive design (mobile, tablet, desktop)
- ✅ Ensure mobile-friendly navigation
- ✅ Test form accessibility
- ✅ Implement loading spinners during API calls
- ✅ Create empty states (no products, no orders)
- ✅ Improve error messages and retry options
- ✅ Add form validation messages
- ✅ Implement success notifications
- ✅ Create `AboutPage`
- ✅ Create `ContactPage`
- ✅ Create `NotFoundPage` (404)
- ✅ Create generic `ErrorPage`

#### Day 14: Testing & Documentation

- ✅ Manual testing of all features:
  - Authentication flow
  - Product catalog and filtering
  - Cart operations
  - PayPal checkout (sandbox)
  - Admin features
- ✅ Cross-browser testing
- ✅ Responsive testing
- ✅ Bug fixes and refinements
- ✅ Create `README.md` with setup instructions
- ✅ Document backend API (Swagger)
- ✅ Create frontend component documentation
- ✅ Create configuration guide (PayPal, OAuth)
- ✅ Create database setup instructions
- ✅ Create comparison document (old vs new)
- ✅ Create example `appsettings.json`
- ✅ Create example `.env` file
- ✅ Document required API keys

---

## Configuration

### Backend Configuration (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=wingtiptoys;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "your-secret-key-min-32-characters",
    "Issuer": "WingtipToys.API",
    "Audience": "WingtipToys.Client",
    "ExpireMinutes": 60,
    "RefreshExpireDays": 7
  },
  "PayPal": {
    "Mode": "sandbox",
    "ApiUsername": "your-api-username",
    "ApiPassword": "your-api-password",
    "ApiSignature": "your-api-signature",
    "ReturnUrl": "http://localhost:5173/checkout/review",
    "CancelUrl": "http://localhost:5173/checkout/cancel"
  },
  "Authentication": {
    "Facebook": {
      "AppId": "your-facebook-app-id",
      "AppSecret": "your-facebook-app-secret"
    },
    "Google": {
      "ClientId": "your-google-client-id",
      "ClientSecret": "your-google-client-secret"
    },
    "Microsoft": {
      "ClientId": "your-microsoft-client-id",
      "ClientSecret": "your-microsoft-client-secret"
    },
    "Twitter": {
      "ConsumerKey": "your-twitter-consumer-key",
      "ConsumerSecret": "your-twitter-consumer-secret"
    }
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    }
  },
  "AllowedHosts": "*",
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

### Frontend Configuration (`.env`)

```env
VITE_API_BASE_URL=https://localhost:7001/api
VITE_PAYPAL_MODE=sandbox
```

---

## Data Migration Strategy

### Same Database Approach

- The new application will use the **same SQL Server database** as the legacy application
- Connection string will be migrated from `Web.config` to `appsettings.json`
- EF Core migrations will be designed to match the existing schema
- **No data loss** - existing data remains intact
- Both applications can theoretically run side-by-side during transition

### Identity Migration Considerations

- User passwords may need rehashing when switching from ASP.NET Identity 2.1 to Core
- Consider creating a migration script for password compatibility
- External authentication mappings will need to be preserved

### Image Files

- Product images stored in `/Catalog/Images/` folder
- Thumbnails stored in `/Catalog/Images/Thumbs/` folder
- New application will maintain the same folder structure
- Image paths in database remain unchanged

---

## Security Considerations

### Authentication

- JWT tokens with secure secret key (minimum 32 characters)
- Refresh token rotation for enhanced security
- HTTP-only cookies option for sensitive tokens
- Token expiration (60 minutes for access, 7 days for refresh)
- Password hashing using ASP.NET Core Identity defaults (PBKDF2)

### Authorization

- Role-based access control (User, Admin)
- Admin endpoints protected with `[Authorize(Roles = "canEdit")]`
- Protected routes in frontend
- Admin role assignment through database seeder

### External Authentication

- OAuth 2.0 for external providers
- Secure storage of client secrets (User Secrets in development, Key Vault in production)
- State validation to prevent CSRF attacks

### API Security

- CORS configuration limiting allowed origins
- Request validation and sanitization
- File upload size limits and type validation
- SQL injection prevention through parameterized queries (EF Core)
- XSS prevention through React's built-in escaping

### PayPal Integration

- Sandbox mode for development/testing
- Production credentials stored securely
- Payment verification before order creation
- Transaction ID storage for audit trail

---

## Testing Strategy

### Backend Testing

- **Unit Tests:** Services and business logic
- **Integration Tests:** API endpoints with in-memory database
- **Database Tests:** EF Core migrations and data access
- **PayPal Integration Tests:** Mock PayPal responses

### Frontend Testing (Optional)

- **Component Tests:** React Testing Library for UI components
- **Integration Tests:** User flow testing
- **E2E Tests:** Playwright or Cypress for critical paths

### Manual Testing Checklist

- ✅ User registration and login
- ✅ External authentication (all providers)
- ✅ Product browsing and filtering
- ✅ Search functionality
- ✅ Add to cart (anonymous and logged-in)
- ✅ Cart operations (update, remove, clear)
- ✅ Cart persistence (LocalStorage)
- ✅ Cart sync after login
- ✅ Checkout flow (full PayPal cycle)
- ✅ Order creation and history
- ✅ Admin product management
- ✅ Image upload and validation
- ✅ Responsive design (mobile, tablet, desktop)
- ✅ Cross-browser compatibility
- ✅ Error handling and recovery

---

## Risk Assessment & Mitigation

### Risks

1. **PayPal API Changes**

   - **Risk:** Current app uses older NVP API which may have limited support
   - **Mitigation:** Evaluate REST API as alternative; implement adapter pattern for easy switching

2. **Image Upload Complexity**

   - **Risk:** Thumbnail generation and file validation
   - **Mitigation:** Use proven libraries (ImageSharp); match original file size/type limits

3. **Session Management**

   - **Risk:** Cart behavior differs from original (localStorage vs session)
   - **Mitigation:** Hybrid approach with backend sync; test thoroughly

4. **External Auth Configuration**

   - **Risk:** OAuth app registration on multiple platforms
   - **Mitigation:** Document registration steps; use sandbox/test apps

5. **Database Compatibility**

   - **Risk:** EF Core migrations might alter existing schema
   - **Mitigation:** Test migrations on database copy first; review SQL before applying

6. **User Password Migration**

   - **Risk:** Password hashing differences between Identity 2.1 and Core
   - **Mitigation:** Research compatibility; implement migration script if needed

7. **Timeline Constraints**
   - **Risk:** 14-day timeline may be tight for full feature parity
   - **Mitigation:** Prioritize core features; defer nice-to-haves; track progress daily

---

## Success Criteria

The modernization will be considered successful when:

✅ All current features are working in the new stack  
✅ Same database is used, with data integrity maintained  
✅ PayPal checkout flow is fully functional (sandbox)  
✅ Admin can add/remove products with image upload  
✅ External authentication is working for all providers  
✅ Responsive UI with Bootstrap 5 works on all devices  
✅ Type-safe TypeScript code with no `any` types  
✅ Clean separation of concerns (backend layers)  
✅ Comprehensive API documentation (Swagger)  
✅ Setup documentation for future developers  
✅ No regression in functionality compared to legacy app

---

## Post-Implementation Considerations

### Phase 7: Future Enhancements (Optional)

- Migrate images to Azure Blob Storage
- Implement caching (Redis) for product catalog
- Add application monitoring (Application Insights)
- Implement CI/CD pipeline (Azure DevOps / GitHub Actions)
- Add comprehensive test coverage
- Implement advanced admin features (analytics, reports)
- Add product reviews and ratings
- Implement email notifications
- Add real-time features (SignalR for order status)

### Deployment Preparation

- Configure production environment variables
- Set up Azure App Service or Container Apps
- Configure Azure SQL Database connection
- Set up Application Insights
- Configure authentication providers for production
- Set up PayPal production account
- Implement health checks
- Configure logging and monitoring
- Set up automated backups

---

## Support & Documentation

### Documentation Deliverables

1. **README.md** - Project overview and quick start
2. **SETUP.md** - Detailed setup instructions
3. **API.md** - API endpoint documentation (Swagger)
4. **MIGRATION.md** - Migration guide from legacy app
5. **ARCHITECTURE.md** - Architecture decisions and patterns
6. **CONTRIBUTING.md** - Development guidelines

### Knowledge Transfer

- Code walkthrough sessions
- Architecture decision records (ADRs)
- Video tutorials for key features
- Developer onboarding guide

---

## Conclusion

This modernization plan provides a comprehensive roadmap for migrating the WingtipToys application from a legacy ASP.NET Web Forms application to a modern, maintainable, and scalable architecture using .NET 8 and React with TypeScript. The phased approach ensures systematic progress while maintaining feature parity with the existing application.

The new application will leverage modern development practices, improve developer experience, enable better testability, and provide a foundation for future enhancements while preserving all existing functionality that users depend on.

---

**Document Version:** 1.0  
**Last Updated:** November 19, 2025  
**Project Start Date:** TBD  
**Estimated Completion:** 14 working days from start
