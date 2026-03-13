using Microsoft.EntityFrameworkCore;

namespace TypicalTechTools.Models
{
    public class ProductLibraryDbContext : DbContext
    {
        public ProductLibraryDbContext(DbContextOptions options):base(options)
        {

        }

        public DbSet<Product> Products { get; set;}
        public DbSet<Comment> Comments { get; set;}
        public DbSet<AdminUser> AdminUsers { get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, ProductCode = 12345, DateCreated = DateTime.Now, ProductName = "Generic Headphones", ProductPrice = 84.99, ProductDescription = "bluetooth headphones with fair battery life and 1 month warranty"},
                new Product { Id = 2, ProductCode = 12346, DateCreated = DateTime.Now, ProductName = "Expensive Headphones", ProductPrice = 149.99, ProductDescription = "bluetooth headphones with good battery life and 6 month warranty"},
                new Product { Id = 3, ProductCode = 12347, DateCreated = DateTime.Now, ProductName = "Name Brand Headphones", ProductPrice = 199.99, ProductDescription = "bluetooth headphones with good battery life and 12 month warranty" },
                new Product { Id = 4, ProductCode = 12348, DateCreated = DateTime.Now, ProductName = "Generic Wireless Mouse", ProductPrice = 39.99, ProductDescription = "simple bluetooth pointing device"},
                new Product { Id = 5, ProductCode = 12349, DateCreated = DateTime.Now, ProductName = "Logitach Mouse and Keyboard", ProductPrice = 73.99, ProductDescription = "mouse and keyboard wired combination"},
                new Product { Id = 6, ProductCode = 12350, DateCreated = DateTime.Now, ProductName = "Logoitach Wireless Mouse", ProductPrice = 149.99, ProductDescription = "quality wireless mouse"}
                );

            modelBuilder.Entity<Comment>().HasData(
                new Comment { CommentId = 1, CreatedDate = DateTime.Now, CommentText = "This is a great product. Highly Recommended.", ProductId = 1},
                new Comment { CommentId = 2, CreatedDate = DateTime.Now, CommentText = "Not worth the excessive price. Stick with a cheaper generic one.", ProductId = 6},
                new Comment { CommentId = 3, CreatedDate = DateTime.Now, CommentText = "A great budget buy. As good as some of the expensive alternatives.", ProductId = 1},
                new Comment { CommentId = 4, CreatedDate = DateTime.Now, CommentText = "Total garbage. Never buying this brand again.", ProductId = 3 },
                new Comment { CommentId = 5, CreatedDate = DateTime.Now, CommentText = "Wonderful product. Amazing!", ProductId = 1},
                new Comment { CommentId = 6, CreatedDate = DateTime.Now, CommentText = "Too pricey. Can get more cheaper than this. Ridiculous.", ProductId = 1 }
                );

            modelBuilder.Entity<AdminUser>().HasData(
                new AdminUser
                {
                    Id = 1,
                    UserName = "Admin",
                    PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword("Password_1"),
                    Role = "Admin"
                },
				new AdminUser
                { 
				    Id = 2,
					UserName = "Glenda",
					PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword("1234"),
                    Role = "User"
				}
                );              
        }

    }
}
