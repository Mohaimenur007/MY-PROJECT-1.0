<div align="center">

# Supershop Management System

**A C# Windows Forms app for running a supermarket**

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows_Forms-0078D6)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)

[Features](#features) · [Set it up](#set-it-up) · [Database](#database) · [Project structure](#project-structure)

</div>

---

## About

A supermarket has to keep track of products, suppliers, staff, customers and sales every day. This desktop app brings that work into one place, with a separate portal for each kind of user. It connects to a **Microsoft SQL Server** database and uses parameterised queries for every read and write.

---

## Features

**Sign in and sign up**
- One sign-in screen sends each user to their own portal: **Admin**, **Cashier** or **Customer**
- New accounts can be created from the sign-up screen
- A *Show password* option on the sign-in form

**Admin portal**
- Add, update and remove **cashiers**
- Add, update and remove **employees**, with salary, contact and address
- Add, update and remove **products**, with price, quantity and supplier
- Add, update and remove **suppliers**
- Add, update and remove **customers**

**Cashier portal**
- View products, customers and orders

**Customer portal**
- Browse the products that are in stock
- Add products to an order list, remove them or clear the list
- See the total, enter the amount paid and get the change back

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

The connection string uses the original developer's computer name, `DESKTOP-F98MDEP\SQLEXPRESS`. Replace it with your own server in every form: use **Edit → Find and Replace → Replace in Files** (Ctrl+Shift+H) in Visual Studio.

```text
Find:     DESKTOP-F98MDEP\\SQLEXPRESS
Replace:  .\\SQLEXPRESS
```

`.\SQLEXPRESS` means SQL Server Express on your own computer.

### 4. Open and run

1. Open **`Supershop Management.csproj`** in Visual Studio.
2. The `Properties` folder is not in this repository. In **Solution Explorer**, delete the five missing `Properties` items, which are marked with a warning icon. The code doesn't use them.
3. Press **F5** to build and run.

### Demo accounts

These accounts are created by the setup script:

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

Each form has a `.cs` file for its code, a `.Designer.cs` file for its layout, and a `.resx` file for its images.

---

## Known limitations

- **Anyone can create an admin account,** because the sign-up form offers the Admin role.
- **Passwords are stored as plain text.**
- **Payments are not saved:** paying works out the change, but it doesn't add an order to `OrderDetails` or reduce the stock.
- **The connection string is repeated in every form,** so it has to be changed in many places.

## Ideas for improvement

- Let only admins create admin and cashier accounts
- Hash passwords before saving them
- Save each payment as an order and reduce the stock in the same transaction
- Keep the connection string in `App.config`
- Add sales reports and low-stock alerts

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
