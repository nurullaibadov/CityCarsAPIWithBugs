using CityCarsAzerbaijan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Persistence.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.ToTable("Cars");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Model)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.DailyPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(c => c.DiscountPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.PlateNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.PlateNumber)
                .IsUnique();

            builder.Property(c => c.Color)
                .HasMaxLength(50);

            builder.Property(c => c.Features)
                .HasMaxLength(1000);

            builder.Property(c => c.Description)
                .HasMaxLength(2000);

            // Relationships
            builder.HasOne(c => c.Brand)
                .WithMany(b => b.Cars)
                .HasForeignKey(c => c.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
