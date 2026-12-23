# Inventory, Sales & Financial Tracking System (C# WinForms & MS SQL)

A desktop inventory, sales, supplier order, and cash-flow management prototype (`StokTakip`) built with **C# (.NET Framework 4.8 Windows Forms)** and **Microsoft SQL Server**. Designed for weight-based (`kg`) wholesale/retail inventory operations with role-based access and automated stock, debt, and ledger updates.

> **Note:** Developed as a functional prototype to practice desktop application architecture, ADO.NET SQL integration, and relational database modeling across 18 MS SQL Server tables.

---

## Key Features

* **Role-Based Authentication (`Form1`):** Authenticates users against the `panel` table and routes them to either the **Admin Panel** (`anamenu1`, `yetki = 1`) or the **Warehouse Staff Panel** (`deposorumlupanel`, `yetki = 0`, restricted to customer and sales operations).
* **Inventory & Product Catalog (`urunbilgisi`, `kategoriekle`, `cinsekle`):** Manages products by barcode, category, type, shelf number (`rafno`), weight (`kilo`), purchase price, and selling price.
* **Sales & Automated Pricing (`satis`, `satislarigoruntule`):**
  * Looks up products by barcode and customers by customer ID.
  * Automatically applies a **10% discount** for registered customers (non-`0000` customer IDs).
  * Automatically deducts sold quantity from product inventory (`urun`) and logs revenue in the `gelir` table.
* **Wholesale Ordering & Debt Tracking (`siparisekle`, `siparislerigoruntule`):**
  * Looks up suppliers by National ID (`tckimlikno`), populates IBAN info, and scores supplier proximity.
  * Automatically increments product stock, updates purchase/sale prices, creates an order record (`siparis`), and logs supplier payables (`borclar`).
* **Payments, Payroll & Cash Flow (`odemeyap`, `odemelerigoruntule`, `personelbilgi`, `gelirgider`):**
  * Supports cash (`Peşin`) and check (`Çek`) payments against supplier debts while logging `odeme` and `gider` entries.
  * Tracks staff payroll (`elemanmaas`) and automatically records salary expenses (`Personel Gideri`).
  * Provides date-range and category filtering for Income vs. Expense with real-time **Net Balance** calculation.
* **Master Data & CRM:** Full CRUD screens for customers (`musteribilgisi`), wholesalers (`toptancibilgisi`), warehouse managers (`deposorumlubilgisi`), personnel (`personelbilgi`), roles (`gorevbilgi`), and system users (`kullaniciekle`).

---

## Tech Stack

* **Language & UI:** C# (.NET Framework 4.8, Windows Forms)
* **Database:** Microsoft SQL Server LocalDB (`(localdb)\MSSQLLocalDB`, 18 tables via `script.sql`)
* **Data Access:** ADO.NET (`System.Data.SqlClient`) & Typed DataSets

---

## How to Run

1. Connect to `(localdb)\MSSQLLocalDB` via **SSMS** or **Visual Studio SQL Server Object Explorer** and create an empty database named `StokTakip`.
2. Open `script.sql` and execute the table creation statements starting from `USE [StokTakip]` to the end of the file.
3. Insert an initial admin account to log in:
   ```sql
   USE [StokTakip];
   INSERT INTO dbo.panel (kullaniciadi, sifre, adi, soyadi, yetki)
   VALUES ('admin', '1234', 'Admin', 'User', 1);



   Open StokTakip.sln in Visual Studio, build, and run (F5).

   Known Limitations & Planned Refactoring
As an early prototype, the following architectural improvements are noted for future iterations:

Parameterized Queries: Replace string-concatenated SQL commands with parameterized SqlCommand queries to prevent SQL injection.

Centralized Configuration: Consolidate form-level connection strings to read from App.config via a shared database helper class.

Security & Schema: Hash user passwords in panel and enforce foreign-key constraints across transactional tables.
