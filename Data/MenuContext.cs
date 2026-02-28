using Menu.Models;
using Microsoft.EntityFrameworkCore;

namespace Menu.Data

{
    public class MenuContext : DbContext
    {
        public MenuContext(DbContextOptions<MenuContext> options): base(options) {


        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DishIngredient>().HasKey(di => new
            {
                di.DishId,
                di.IngredientId,

            });
            modelBuilder.Entity<DishIngredient>().HasOne(d=> d.Dish).WithMany(di=>di.DishIngredient).HasForeignKey(d => d.DishId);
            modelBuilder.Entity<DishIngredient>().HasOne(i => i.Ingredient).WithMany(di => di.DishIngredient).HasForeignKey(i => i.IngredientId);

            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Rajma", Price = 320, ImageUrl = "https://ranveerbrar.com/wp-content/uploads/2023/02/Kashmiri-rajma.jpg" });

            modelBuilder.Entity<Ingredient>().HasData(new Ingredient { Id = 1, Name = "Rice" }, new Ingredient { Id=2, Name="Dhaniya"});
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DishIngredient>().HasData(
                new DishIngredient { DishId = 1, IngredientId = 1 },
                new DishIngredient { DishId=1, IngredientId=2});

        }

        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<DishIngredient> DishIngredients { get; set; }
    }
}
