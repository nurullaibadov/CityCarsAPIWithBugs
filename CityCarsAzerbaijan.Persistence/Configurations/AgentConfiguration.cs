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
    public class AgentConfiguration : IEntityTypeConfiguration<Agent>
    {
        public void Configure(EntityTypeBuilder<Agent> builder)
        {
            builder.ToTable("Agents");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.EmployeeId)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(a => a.EmployeeId)
                .IsUnique();

            builder.Property(a => a.Department)
                .HasMaxLength(100);

            builder.Property(a => a.CommissionRate)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);
        }
    }
}
