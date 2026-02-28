# 🍽️ Menu Search Application (ASP.NET Core MVC)



This project is a **.NET Core MVC web application** that allows users to **search dishes based on their name and ingredients**.

It demonstrates **ASP.NET Core MVC architecture**, **Entity Framework Core**, **LINQ queries**, and **Many-to-Many relationships** using SQL Server (SSMS).

---<img width="1904" height="1079" alt="Screenshot 2026-02-28 213918" src="https://github.com/user-attachments/assets/6a2c843c-5687-42f5-85d3-02de77d0d2c3" />
<img width="1898" height="1079" alt="Screenshot 2026-02-28 213908" src="https://github.com/user-attachments/assets/badb4fd8-404f-46a9-bd28-d5dc127413c9" />
<img width="1824" height="1037" alt="Screenshot 2026-02-28 213949" src="https://github.com/user-attachments/assets/b0821b68-140b-4532-b6ae-3f0f8bd71fa7" />
<img width="1913" height="1073" alt="Screenshot 2026-02-28 213934" src="https://github.com/user-attachments/assets/d460693e-a22b-4f02-96d4-b58df98b3345" />


# 🚀 Features

* 🔍 **Search dishes by name**
* 🧂 View **ingredients used in each dish**
* 🔗 Implemented **Many-to-Many relationship (Dish ↔ Ingredient)**
* 🗃️ Uses **SQL Server (SSMS)** for database management
* ⚡ Efficient **LINQ queries with Include & Select**
* 🧠 Demonstrates **Entity Framework Core Code First**

---

# 🧱 Project Architecture

```text id="4ij5me"
Client (Browser)
        ↓
MVC Controller
        ↓
Entity Framework (DbContext)
        ↓
SQL Server (SSMS)
```

---

# 📦 Technologies Used

* ASP.NET Core MVC (.NET 6/7/8)
* Entity Framework Core
* SQL Server Management Studio (SSMS)
* LINQ
* C#
* Razor Views

---

# 🧠 Database Design

This application uses a **Many-to-Many relationship** between dishes and ingredients.

```text id="8qwhlu"
Dish (1) --------< DishIngredient >-------- (1) Ingredient
          (Many)                 (Many)
```

---

# 🗂️ Models

## 🍛 Dish

```csharp id="p0a6hz"
public class Dish
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public double Price { get; set; }

    public List<DishIngredient>? DishIngredient { get; set; }
}
```

---

## 🧂 Ingredient

```csharp id="7svsqg"
public class Ingredient
{
    public int Id { get; set; }
    public string? Name { get; set; }

    public List<DishIngredient>? DishIngredient { get; set; }
}
```

---

## 🔗 DishIngredient (Join Table)

```csharp id="5k2h6a"
public class DishIngredient
{
    public int DishId { get; set; }
    public Dish? Dish { get; set; }

    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
}
```

---

# 🔍 Search Functionality

The core feature of this project is **searching dishes**.

### ✔ Example LINQ Query

```csharp id="c1xpxg"
var dishes = _context.Dishes
    .Include(d => d.DishIngredient)
    .ThenInclude(di => di.Ingredient)
    .Where(d => d.Name.Contains(searchTerm))
    .ToList();
```

---

### 🔎 What this does

* Filters dishes by **name**
* Loads **related ingredients**
* Displays dishes along with their ingredients in the UI

---

# ⚙️ DbContext Configuration

```csharp id="j9sy2a"
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<DishIngredient>()
        .HasKey(di => new { di.DishId, di.IngredientId });

    modelBuilder.Entity<DishIngredient>()
        .HasOne(di => di.Dish)
        .WithMany(d => d.DishIngredient)
        .HasForeignKey(di => di.DishId);

    modelBuilder.Entity<DishIngredient>()
        .HasOne(di => di.Ingredient)
        .WithMany(i => i.DishIngredient)
        .HasForeignKey(di => di.IngredientId);
}
```

---

# 🗃️ Database (SSMS)

The project uses **SQL Server Management Studio (SSMS)** to manage the database.

### Tables Created:

* Dishes
* Ingredients
* DishIngredients (Join Table)

---

# 📥 Getting Started

## 1️⃣ Clone Repository

```bash id="y5snlo"
git clone https://github.com/your-username/MenuSearchApp.git
cd MenuSearchApp
```

---

## 2️⃣ Configure Database

Update `appsettings.json`:

```json id="7qyd7m"
"ConnectionStrings": {
  "DefaultConnectionString": "Data Source=YOUR_SERVER;Initial Catalog=Menu_Database;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"
}
```

---

## 3️⃣ Run Migration

```bash id="l51p9j"
Add-Migration InitialCreate
Update-Database
```

---

## 4️⃣ Run Application

```bash id="ij7ydr"
dotnet run
```

---

# 🧠 Concepts Demonstrated

✔ ASP.NET Core MVC Architecture
✔ Entity Framework Core
✔ Code First Approach
✔ Many-to-Many Relationships
✔ LINQ Queries (Include, Where)
✔ Search Implementation
✔ SQL Server + SSMS Integration

---

# 📸 Future Improvements

* Add filtering by ingredient
* Add sorting (price/name)
* Add pagination
* Add CRUD functionality

---

# 👨‍💻 Author

Yash Sharma

GitHub: https://github.com/yashsharma-31

---

# ⭐ If you like this project

Give it a ⭐ on GitHub and share it 🚀

---
