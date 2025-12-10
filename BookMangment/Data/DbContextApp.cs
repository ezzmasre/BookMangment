using BookMangment.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookMangment.Data
{
    public class DbContextApp:IdentityDbContext <AppUser>
    {
        public DbContextApp(DbContextOptions<DbContextApp> options):base (options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book_Author>().HasOne(b => b.books)
                .WithMany(ba => ba.book_Authors).HasForeignKey(bi => bi.BookId);
            modelBuilder.Entity<Book_Author>().HasOne(b => b.author)
                .WithMany(ba => ba.book_Authors).HasForeignKey(bi => bi.AuthorId);
        }
        public DbSet<Book> books { get; set; }
        public DbSet<Author> authors { get; set; }

        public DbSet<Publisher> publishers { get; set; }

        public DbSet<Book_Author> Book_Authors { get; set; }
        public DbSet<RefreshToken> refreshTokens { get; set; }


    }
}
