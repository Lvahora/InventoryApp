using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace InventoryApp;

public class InventoryItem
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [MaxLength(100)]
    public string Patronymic { get; set; } = "";

    [Required, MaxLength(50)]
    public string InventoryNumber { get; set; } = "";

    [Required, MaxLength(50)]
    public string EquipmentType { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Cost { get; set; }

    [MaxLength(200)]
    public string Location { get; set; } = "";

    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
}

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(i => i.InventoryNumber)
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.InventoryNumber)
            .HasMaxLength(50);
    }
}