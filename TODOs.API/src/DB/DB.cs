using Microsoft.EntityFrameworkCore;
using TODOs.Models.Entities;
using TODOs.Models.Enums;


namespace TODOs.API.DB;

public class Db(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Todo> Todos => Set<Todo>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(model =>
        {
            model.HasKey(u => u.Id); // Primary Key
            model.Property(u => u.Name).IsRequired().HasMaxLength(50).HasColumnName("name");
            model.Property(u => u.Email).IsRequired().HasMaxLength(100).HasColumnName("email");
            model.HasIndex(u => u.Email).IsUnique(); // Unique email
            model.Property(u => u.Password).IsRequired().HasMaxLength(100).HasColumnName("password"); // Hashed
            model.Property(u => u.Role).HasDefaultValue(Role.User).HasColumnName("role").HasSentinel(Role.User); // Admin or User
            model.Property(u => u.CreatedAt).IsRequired().HasColumnName("created_at").HasDefaultValueSql("now()");
            model.Property(u => u.UpdatedAt).IsRequired().HasColumnName("updated_at").HasDefaultValueSql("now()");
            model.HasMany(u => u.ToDos).WithOne(t => t.User).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade); // One to Many relationship
        });

        modelBuilder.Entity<Todo>(model =>
        {
            model.HasKey(t => t.Id); // Primary Key
            model.Property(t => t.Task).IsRequired().HasMaxLength(100).HasColumnName("task");
            model.Property(t => t.Status).IsRequired().HasColumnName("status").HasDefaultValue(Status.Pending); // Pending, Completed, Cancelled
            model.Property(t => t.CreatedAt).IsRequired().HasColumnName("created_at").HasDefaultValueSql("now()");
            model.Property(t => t.UpdatedAt).IsRequired().HasColumnName("updated_at").HasDefaultValueSql("now()");
            model.Property(t => t.DueAt).IsRequired().HasColumnName("due_at").HasDefaultValueSql("now()");
            model.HasOne(t => t.User).WithMany(u => u.ToDos).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade); // Many to One relationship
        });

    }
}
