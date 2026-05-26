using Microsoft.EntityFrameworkCore;

namespace domashki;

internal class Db: DbContext
{
    public DbSet<book> books { get; set; }

    public Db()
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=p42_books;Trusted_Connection=True;Encrypt=False;");

}