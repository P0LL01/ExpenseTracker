# 💰 ExpenseTracker

![Dashboard Screenshot](wwwroot/images/screenshot.PNG)

A modern, responsive web application built with **ASP.NET Core MVC** to help users track their daily expenses, manage categories, and visualize their spending habits.

![Project Status](https://img.shields.io/badge/Status-Active_Development-green)
![.NET Version](https://img.shields.io/badge/.NET-6.0-purple)
![Database](https://img.shields.io/badge/Database-MySQL-blue)

## 📋 Table of Contents
- [About the Project](#about-the-project)
- [Tech Stack](#tech-stack)
- [Key Features](#key-features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Database Setup (Docker)](#database-setup-docker)
- [Future Roadmap](#future-roadmap)
- [License](#license)

---

## 🧐 About the Project
**ExpenseTracker** was created to simplify personal finance management. It allows users to log expenses with details like title, amount, date, and category. The application persists data using a MySQL database and features a clean, user-friendly interface built with Bootstrap 5.

## 🛠 Tech Stack
* **Framework:** ASP.NET Core 6.0 MVC
* **Language:** C#
* **Database:** MySQL (running via Docker)
* **ORM:** Entity Framework Core (Code-First approach)
* **Frontend:** HTML5, CSS3, Razor Views, Bootstrap 5
* **Icons:** Bootstrap Icons
* **Illustrations:** unDraw

---

## ✨ Key Features
* **Add New Expenses:** Intuitive form with date pickers and category selection.
* **Expense History:** View a complete list of all recorded transactions.
* **Dynamic Dashboard:** Animated landing page with quick action buttons.
* **Total Calculation:** Automatically calculates the total amount spent.
* **Database Integration:** Persistent storage using MySQL.
* **Responsive Design:** Works seamlessly on desktop and mobile devices.

---

## 📂 Project Structure
For developers exploring the code, here is how the solution is organized:

* **`Controllers/`**: Handles the logic.
    * `HomeController.cs`: Manages the Dashboard, Expense creation, and listing logic.
* **`Models/`**: Defines the data structure.
    * `Expense.cs`: The main class representing a single transaction (Id, Amount, Category, etc.).
* **`Views/`**: The User Interface (Razor Pages).
    * `Home/Index.cshtml`: The landing page with hero section and animations.
    * `Home/Expenses.cshtml`: The table view displaying the list of expenses.
    * `Home/EditExpense.cshtml`: The form to create or update entries.
* **`Data/`**: Database configuration.
    * `ExpenseDbContext.cs`: Manages the connection between the C# models and the MySQL database.
* **`wwwroot/`**: Static files (CSS, Images, Javascript libraries).

---

## 🚀 Getting Started

### Prerequisites
* [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
* [Docker Desktop](https://www.docker.com/products/docker-desktop) (For the database)
* Visual Studio Code or Visual Studio 2022

### Installation

1.  **Clone the repository**
    ```bash
    git clone [https://github.com/P0LL01/ExpenseTracker.git](https://github.com/P0LL01/ExpenseTracker.git)
    cd ExpenseTracker
    ```

2.  **Configure the Database**
    This project uses MySQL. You can install MySQL locally or run it in a Docker container (Recommended).
    
    *See the [Database Setup](#database-setup-docker) section below.*

3.  **Update Connection String**
    Open `appsettings.json` and ensure the connection string matches your database credentials:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "server=localhost;port=3306;user=YOUR_USER;password=YOUR_PASSWORD;database=ExpenseTracker;"
    }
    ```

4.  **Run Migrations**
    Create the database and tables automatically:
    ```bash
    dotnet ef database update
    ```

5.  **Run the Application**
    ```bash
    dotnet run
    ```
    Open your browser and navigate to `https://localhost:7292` (or the port shown in your terminal).

---

## 🐳 Database Setup (Docker)
To run the MySQL database in a container exactly as this project expects, run the following command in your terminal:

```bash
docker run --name mysql-expensetracker -e MYSQL_ROOT_PASSWORD=root -e MYSQL_DATABASE=ExpenseTracker -p 3306:3306 -d mysql:latest

```

User: root

Password: root

Port: 3306

Database Name: ExpenseTracker

## 🗺 Future Roadmap
[ ] User Authentication: Login and Register system (Identity).

[ ] Per-User Data: Ensure users only see their own expenses.

[ ] Charts & Graphs: Visual breakdown of spending by category.

[ ] Export Options: Export data to PDF or Excel.

## 📝 License
This project is open-source and available under the MIT License.

Copyright © 2025 ExpenseTracker. Assets and illustrations provided by unDraw.
