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
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.ReservationNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(r => r.ReservationNumber)
                .IsUnique();

            builder.Property(r => r.DailyRate)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.SubTotal)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.DiscountAmount)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(r => r.TaxAmount)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(r => r.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.PickupLocation)
                .HasMaxLength(200);

            builder.Property(r => r.ReturnLocation)
                .HasMaxLength(200);

            builder.Property(r => r.SpecialRequests)
                .HasMaxLength(1000);

            builder.Property(r => r.CancellationReason)
                .HasMaxLength(500);

            // Relationships
            builder.HasOne(r => r.Car)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Customer)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Agent)
                .WithMany(a => a.ManagedReservations)
                .HasForeignKey(r => r.AgentId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
