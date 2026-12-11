using ExpenseAPIApplication.Model;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAPIApplication.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions <ApplicationDbContext> options):base(options)
    {

    }

    public DbSet<Expenses> Expenses{ get; set; }
    public DbSet<Category> Categories { get; set; }


}

