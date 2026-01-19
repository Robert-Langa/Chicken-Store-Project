namespace Midterm.Data;

using Microsoft.EntityFrameworkCore;
using Midterm.Models;

//I created an ApplicationDbContext that will have a data base called chickens and it was set as seen in line13
//This helps us to connect to our data base
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
    { }

    public DbSet<Chicken> Chickens { get; set; }

}