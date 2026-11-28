using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace EmployeeManagement.Infrastructure.Data;

public sealed class EmployeeManagementDbContext(DbContextOptions<EmployeeManagementDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();
        employee.ToTable("Employees");
        employee.HasKey(x => x.Id);
        employee.Property(x => x.Id).ValueGeneratedNever();
        employee.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
        employee.Property(x => x.LastName).HasMaxLength(80).IsRequired();
        employee.Property(x => x.Email).HasMaxLength(254).IsRequired();
        employee.HasIndex(x => x.Email).IsUnique();
        employee.Property(x => x.DepartmentId).IsRequired();
        employee.Property(x => x.Role).HasConversion<int>();
        employee.Property(x => x.Compensation).HasConversion(
            new ValueConverter<Compensation, string>(
                value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => JsonSerializer.Deserialize<Compensation>(value, (JsonSerializerOptions?)null)))
            .HasColumnType("TEXT").IsRequired();
        employee.Property(x => x.Address).HasConversion(
            new ValueConverter<Address?, string?>(
                value => value == null ? null : JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => value == null ? null : JsonSerializer.Deserialize<Address>(value, (JsonSerializerOptions?)null)))
            .HasColumnType("TEXT");
        employee.HasDiscriminator<EmployeeRole>("EmployeeType")
            .HasValue<Employee>(EmployeeRole.Staff)
            .HasValue<Manager>(EmployeeRole.Manager);

        var department = modelBuilder.Entity<Department>();
        department.ToTable("Departments");
        department.HasKey(x => x.Id);
        department.Property(x => x.Id).ValueGeneratedNever();
        department.Property(x => x.Name).HasMaxLength(100).IsRequired();
        department.Property(x => x.Code).HasConversion<int>().IsRequired();
        department.HasIndex(x => x.Name).IsUnique();
        department.HasData(
            new { Id = Guid.Parse("b661be5d-84ef-4af1-97e2-beb295c7377c"), Name = "Engineering", Code = DepartmentCode.Engineering },
            new { Id = Guid.Parse("ae2b4437-c063-470c-b722-03a8f1309cdb"), Name = "People", Code = DepartmentCode.People });

        employee.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
    }
}
