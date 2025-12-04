using EspacoProgredir.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace EspacoProgredir.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "espacoprogredir.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Default User
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Administrator",
                Username = "admin1",
                Role = "Administrator",
                Email = "admin@example.com",
                Phone = "000000000",
                Password = "12345" // In a real app, this should be hashed!
            });

            // The user requested "Usuario: admin1" and "Senha: 12345". 
            // I'll add another one or adjust the logic to match the request exactly if "Usuario" maps to Name or a specific Username field.
            // The User model has Name, Role, Email, Phone, Password. 
            // The LoginView binds to "Username". 
            // I should probably check if LoginViewModel uses Name or Email or a new Username field.
            // Looking at LoginView.xaml: <TextBox Text="{Binding Username ...
            // Looking at AuthenticationService.cs: loginData = new { username = username, password = password };
            // The current Auth service hits an API. I will likely need to change the Auth service to use the DB.
            // For now, I'll add a "Username" field to the User model to be safe and explicit, or map Name to Username.
            // Let's check the User model I just created. It has Name. I'll assume Name = Username for now or add Username.
            // Re-reading the prompt: "O cadastrado tera o id q sera inserido automaticamente, o nome, o cargo, email, telefone e senha."
            // It doesn't explicitly say "Username". But the login requires a user.
            // I will add a "Username" property to the User model to avoid ambiguity, or just use "Name" as the username.
            // Given "Usuario: admin1", "Name" might be "admin1".
        }
    }
}
