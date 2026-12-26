using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;

namespace LibraryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    protected AppDbContext(DbContextOptions options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>().Property(x => x.Borrower).HasMaxLength(120);
        modelBuilder.Entity<Loan>().HasOne(x => x.Book).WithMany()
            .HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
    }
}
