# Pearl Petal

An ASP.NET Core MVC online store for fine pearl jewellery, with customer accounts,
a shopping bag, Cash on Delivery checkout, and an admin panel.

## Features

- Register, log in, and manage your profile and delivery addresses
- Browse by category (earrings, necklaces, rings, bracelets, gift cards) and search
- Shopping bag with quantity limits based on stock
- Checkout with Cash on Delivery and order history
- Product reviews, moderated by admins
- Admin panel for products, categories, platforms, orders, reviews, and reports

## Technology

ASP.NET Core (.NET 10), Entity Framework Core, ASP.NET Core Identity, SQL Server,
Bootstrap 5, Docker Compose, and xUnit tests.

## Running with Visual Studio

1. Open `PearlPetal.sln`.
2. Set the admin and customer seed accounts with user secrets in the `PearlPetal.Web` folder.
3. Press F5. The database is created automatically.

## Running with Docker

1. Copy `.env.example` to `.env` and set your passwords.
2. Run `docker compose up --build` from the solution folder.
3. Open http://localhost:8080.

## Tests

Run `dotnet test` from the solution folder.
