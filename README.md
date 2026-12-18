<div align="center">

# Supershop Management System

**A C# Windows Forms app for running a supermarket, plus a 3D web version you can try in the browser**

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows_Forms-0078D6)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Web](https://img.shields.io/badge/Web-HTML_·_CSS_·_JS-F7DF1E?logo=javascript&logoColor=black)

[**▶ Try the web version**](https://mohaimenur007.github.io/MY-PROJECT-1.0/) · [Features](#features) · [Screenshots](#web-version-screenshots) · [Set it up](#set-it-up) · [Database](#database)

<br>

<img src="screenshots/how-it-works.gif" alt="3D isometric animation of a supermarket: a supplier truck delivers stock, a customer fills a trolley, the cashier rings up the sale and prints a receipt, the order is saved and stock drops, and the admin dashboard updates" width="100%">

<sub>How it works: stock arrives → customer shops → cashier takes payment → order saved and stock reduced → admin dashboard</sub>

</div>

---

## About

A supermarket has to keep track of products, suppliers, staff, customers and sales every day. This app brings that work into one place, with a separate portal for each kind of user.

It comes in two versions:

- **Desktop app** in C# Windows Forms, connected to a **Microsoft SQL Server** database. Every read and write uses parameterised queries.
- **Web version** in plain HTML, CSS and JavaScript, with a clean light design and motion. It opens with a landing page: a 3D store shelf that follows your mouse, and a scroll-driven walk-through of one sale from delivery to receipt. It runs in any browser and saves its data in that browser. [Open it here.](https://mohaimenur007.github.io/MY-PROJECT-1.0/)

---

## Features

**Sign in and sign up**
- One sign-in screen sends each user to their own portal: **Admin**, **Cashier** or **Customer**
- The sign-up screen creates **customer** accounts only; staff accounts are made by the admin
- Passwords are stored as salted PBKDF2 hashes, and a clear message is shown when a sign-in fails

**Admin portal**
- Add, update and remove **cashiers**, **employees**, **products**, **suppliers** and **customers**
- Web version: a dashboard with sales figures, a 7-day sales chart you can hover, best sellers, and a restock list for items running low

**Cashier portal**
- View products, customers and orders
- Web version: a point-of-sale screen for taking payments at the counter

**Customer portal**
- Browse the products that are in stock and build an order
- See the total, enter the amount paid and get the change back
- **Pay and save the order:** the order is saved to `OrderDetails` and the stock goes down in one database transaction, then a receipt is printed

**Look and feel**
- Desktop: one shared theme for every form, with a clean font, flat buttons that fade on hover, styled tables and a fade-in when a form opens
- Web: a 3D shelf on the landing page, product packs that turn in 3D on hover, items that fly into the cart, smooth page transitions, and a receipt that prints out

---

## Web version screenshots

| Landing page | Admin dashboard |
|:---:|:---:|
| <img src="screenshots/web-home.jpg" alt="Web landing page with a 3D store shelf" width="100%"> | <img src="screenshots/web-dashboard.jpg" alt="Admin dashboard with revenue, a sales chart, restock list and best sellers" width="100%"> |
| **Shop** | **Receipt** |
| <img src="screenshots/web-shop.jpg" alt="Customer shop with 3D product boxes and a cart" width="100%"> | <img src="screenshots/web-receipt.jpg" alt="Receipt after paying for an order" width="100%"> |
| **Products (admin)** | **Point of sale (cashier)** |
| <img src="screenshots/web-products.jpg" alt="Product table with add, edit and remove" width="100%"> | <img src="screenshots/web-pos.jpg" alt="Cashier point-of-sale screen" width="100%"> |

All names and numbers in the screenshots are sample data. To try it, open **[the web version](https://mohaimenur007.github.io/MY-PROJECT-1.0/)** and pick a demo account on the sign-in screen. Your changes are saved in your browser only.

---

## Set it up

### Requirements

- Windows with **Visual Studio** (2019 or later) and the *.NET desktop development* workload
- **SQL Server Express** with SQL Server Management Studio (SSMS)

### 1. Get the code

```bash
git clone https://github.com/Mohaimenur007/MY-PROJECT-1.0.git
```

### 2. Create the database

Open SSMS, connect to your SQL Server Express instance, and run the [setup script](#setup-script) below. It creates a database named **`Users`** with every table the app uses, plus one account for each role.

### 3. Point the app to your SQL Server

The connection string is kept in one place, **`App.config`**:

```xml
<connectionStrings>
  <add name="SupershopDb"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=Users;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

`.\SQLEXPRESS` means SQL Server Express on your own computer. If your server has another name, change it here only.

### 4. Open and run

1. Open **`Supershop Management.csproj`** in Visual Studio.
2. The `Properties` folder is not in this repository. In **Solution Explorer**, delete the five missing `Properties` items, which are marked with a warning icon. The code doesn't use them.
3. Press **F5** to build and run.

### Demo accounts

These accounts are created by the setup script. Their passwords start as plain text and are changed to hashes automatically the first time each one signs in:

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `admin123` |
| Cashier | `cashier` | `cashier123` |
| Customer | `customer` | `customer123` |

---

## Database

The app reads and writes these tables in the `Users` database:

| Table | Holds |
|---|---|
| `Users` | Sign-in accounts for admins, cashiers and customers, with name, address and contact |
| `Employee` | Staff records with salary, contact and address |
| `Products` | Products with price, quantity in stock and supplier |
| `Suppliers` | Supplier names, addresses and contacts |
| `OrderDetails` | Orders shown in the cashier portal |

### Setup script

```sql
CREATE DATABASE Users;
GO
USE Users;
GO

CREATE TABLE Users (
    UserId   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role     NVARCHAR(20)  NOT NULL,   -- 'Admin', 'Cashier' or 'Customer'
    Name     NVARCHAR(100),
    Address  NVARCHAR(200),
    Contact  NVARCHAR(30)
);

CREATE TABLE Employee (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EName      NVARCHAR(100) NOT NULL,
    Password   NVARCHAR(100),
    Salary     DECIMAL(12,2),
    Contact    NVARCHAR(30),
    Address    NVARCHAR(200)
);

CREATE TABLE Suppliers (
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    SName      NVARCHAR(100) NOT NULL,
    Address    NVARCHAR(200),
    Contact    NVARCHAR(30)
);

CREATE TABLE Products (
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Price       DECIMAL(12,2) NOT NULL,
    SupplierId  INT REFERENCES Suppliers(SupplierId),
    Quantity    INT NOT NULL DEFAULT 0
);

CREATE TABLE OrderDetails (
    OrderId     INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100),
    Quantity    INT,
    Price       DECIMAL(12,2),
    TotalAmount DECIMAL(12,2),
    OrderDate   DATETIME DEFAULT GETDATE()
);

INSERT INTO Users (Username, Password, Role, Name) VALUES
    ('admin',    'admin123',    'Admin',    'Store Admin'),
    ('cashier',  'cashier123',  'Cashier',  'Front Desk'),
    ('customer', 'customer123', 'Customer', 'Sample Customer');

INSERT INTO Suppliers (SName, Address, Contact) VALUES ('Fresh Farms Ltd', 'Dhaka', '01700000000');
INSERT INTO Products (ProductName, Price, SupplierId, Quantity) VALUES
    ('Rice 5 kg', 450.00, 1, 40),
    ('Lentils 1 kg', 140.00, 1, 60),
    ('Cooking oil 1 L', 190.00, 1, 35);
```

The table and column names come from the app's own queries. The column types are reasonable choices that match the values the forms send.

---

## Project structure

| File | Screen |
|---|---|
| `Program.cs` | Entry point: opens the sign-in screen |
| `Form1` | Sign in |
| `Form3` | Sign up |
| `Form4` | Admin portal |
| `Form5` | Cashier accounts (admin) |
| `Form6` | Employee records (admin) |
| `FormProduct` | Product records (admin) |
| `FormSupplier` | Supplier records (admin) |
| `FormCustomer` | Customer accounts (admin) |
| `Form2` | Cashier portal |
| `FormShowProducts` | Product list (cashier) |
| `FormCustomerShow` | Customer list (cashier) |
| `FormShowOrder` | Order list (cashier) |
| `FormCustomerPortal` | Shopping and payment (customer) |
| `Db.cs` | Reads the connection string from `App.config` |
| `Passwords.cs` | Hashes and checks passwords |
| `UiTheme.cs` | Shared look for every form |
| `docs/index.html` | The web version: one file with no libraries |

Each form has a `.cs` file for its code, a `.Designer.cs` file for its layout, and a `.resx` file for its images.

---

## Fixed in this version

| Before | Now |
|---|---|
| Anyone could create an admin account from the sign-up form | Sign-up makes customer accounts only |
| Passwords were stored as plain text | New passwords are saved as salted PBKDF2 hashes; old plain-text passwords are upgraded when the user signs in |
| Paying worked out the change but saved nothing | The order is saved and the stock reduced in one transaction; it fails safely if there isn't enough stock |
| The connection string was copied into every form | It is read from `App.config` by `Db.cs` |
| A failed sign-in showed no message | It now says the username or password is wrong |
| Customers added by the admin couldn't sign in | They are saved with the same password hash as everyone else |

New files: `Db.cs` (connection string), `Passwords.cs` (hashing and checking passwords), `UiTheme.cs` (the shared look), and `docs/index.html` (the web version).

> **Note:** these C# changes were written and reviewed without a Windows build machine. Build the project in Visual Studio before using it, and report any compile error.

## Ideas for next steps

- Sales reports by day and by product in the desktop app
- Low-stock alerts in the admin portal of the desktop app
- Barcode scanning at the counter

---

## What I learned

- Building multi-form desktop apps with C# and Windows Forms
- Connecting to SQL Server with ADO.NET and parameterised queries
- Role-based navigation between portals
- CRUD (create, read, update, delete) operations on related tables

## Author

**Mohaimenur Rahman Mahin**, B.Sc. in Computer Science and Engineering, American International University-Bangladesh (AIUB)

## License

**All rights reserved.** © 2026 Mohaimenur Rahman Mahin. You are welcome to view this repository, but you need my written permission to copy, download for reuse, modify or share any part of it. To ask, email [mohaimenurrahmanmahin6883@gmail.com](mailto:mohaimenurrahmanmahin6883@gmail.com). See [LICENSE](LICENSE) for the full terms.
