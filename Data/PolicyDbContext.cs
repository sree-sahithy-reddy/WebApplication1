using Microsoft.EntityFrameworkCore;

public class PolicyDbContext : DbContext
{
    public PolicyDbContext(DbContextOptions<PolicyDbContext> options) : base(options) { }

    public DbSet<Policy> Policies { get; set; }
}