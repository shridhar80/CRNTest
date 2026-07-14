using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Table Name
            builder.ToTable("Product");

            // Primary Key
            builder.HasKey(p => p.Id);

            // Identity Column
            builder.Property(p => p.Id)
                   .ValueGeneratedOnAdd();

            // ProductName
            builder.Property(p => p.ProductName)
                   .IsRequired()
                   .HasMaxLength(255);

            // CreatedBy
            builder.Property(p => p.CreatedBy)
                   .IsRequired()
                   .HasMaxLength(100);

            // CreatedOn
            builder.Property(p => p.CreatedOn)
                   .IsRequired();

            // ModifiedBy
            builder.Property(p => p.ModifiedBy)
                   .HasMaxLength(100);

            // ModifiedOn
            builder.Property(p => p.ModifiedOn);
        }
    }
}
