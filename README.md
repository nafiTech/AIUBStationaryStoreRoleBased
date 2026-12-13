# AIUB Stationery Store

A desktop inventory management application for a stationery store, built with **C# Windows Forms** and **SQL Server**.

## Features

### Authentication
- Login / Create Account / Logout
- PBKDF2 password hashing
- Input validation (name, phone, username, password)

### Role-based access control 
Access is enforced via **form inheritance** (`BaseForm`), not hard-coded checks in every handler.

| Role       | Permissions                                              |
|------------|----------------------------------------------------------|
| Customer   | Log in, view & search products                           |
| Admin      | Customer permissions + product CRUD + category management|

- **frmMain** — all authenticated users; input panel only for Admin  
- **frmCategories** — Admin-only (`RequiresAdmin => true`)  
- Role chosen at registration: **Customer** or **Admin**

### Product & category management
- Search, low-stock highlight
- Add / update / delete products (Admin)
- Manage categories (Admin); delete blocked if products use the category

### Security & data
- Parameterized SQL only
- Connection string in `App.config`
- Session holds the current user after login

## Tech stack
Windows Forms (.NET 10), C#, SQL Server Express, Microsoft.Data.SqlClient

## How to run
1. Run `Database\AIUBStationeryStore.sql` in SSMS against `.\SQLEXPRESS`
2. Open `AIUBStationeryStore.sln` → F5
3. Create an account and choose **Customer** or **Admin**

## Connection string
`Data Source=.\SQLEXPRESS;Initial Catalog=dbAIUBStore;Integrated Security=True;TrustServerCertificate=True;`
