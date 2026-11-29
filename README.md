# Inventory Management System

An academic inventory-management web application built with **C#**, **ASP.NET MVC 5**, **.NET Framework 4.8.1**, and **Microsoft SQL Server**.

Developed as part of my computer science / programming coursework at LaSalle College.

## Features implemented in the source code

- View inventory items with total product count, quantity, and inventory value summaries.
- Create, view, edit, and delete products.
- Search products by keyword and filter by category.
- Identify low-stock products on a dedicated page.
- Validate product information, including prices, non-negative quantities, category selection, and duplicates within a category.
- Store products and categories in SQL Server using a repository layer and parameterized SQL queries.

## Technologies and concepts

- C#, ASP.NET MVC 5, Razor views, .NET Framework 4.8.1
- ADO.NET (`SqlConnection`, `SqlCommand`), Microsoft SQL Server
- HTML/CSS, Bootstrap and JavaScript assets
- Object-oriented programming, MVC, CRUD, data validation and relational database design

## Project structure

```text
MidTerm.sln
MidTerm/
  Controllers/
  Data/
  Models/
  Views/
  Content/
  Scripts/
database/
  InventoryManagerDB.sql
```

## Running locally

1. On **Windows**, install Visual Studio with ASP.NET/.NET Framework development support and the **.NET Framework 4.8.1 targeting pack**, plus Microsoft SQL Server.
2. Open `database/InventoryManagerDB.sql` in SQL Server Management Studio and execute it against your local server. It creates the `InventoryManagerDB` database, tables, and sample data.
3. Open `MidTerm.sln` in Visual Studio and restore the project's NuGet packages.
4. Check the `InventoryConnection` entry in `MidTerm/Web.config`. The included configuration uses a local SQL Server instance (`Data Source=(local)`) and Windows integrated authentication. Change it to match your development environment if necessary. **Do not commit personal credentials.**
5. Build the solution and run it with IIS Express / Visual Studio. Navigate to the products page using the application navigation.

This is a **classic ASP.NET MVC 5 / .NET Framework** project, not ASP.NET Core, and cannot be hosted directly as a dynamic application using GitHub Pages.

## Screenshots

Application screenshots can be added to a `screenshots/` folder after the project is run and verified.

## Status

Academic project. Code and database setup script are provided; a successful build and runtime test have **not** been independently verified for this portfolio copy.

## Author

**Romain Maignan** — Computer Science Technology (Programming), LaSalle College

[GitHub profile](https://github.com/romain1maignan) · [Portfolio](https://romain1maignan.github.io/)
