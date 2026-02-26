using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfiguration : IEntityTypeConfiguration<ProductModel>
{
       public void Configure(EntityTypeBuilder<ProductModel> builder)
       {
              builder.ToTable("Products");

              builder.HasKey(p => p.Id);

              builder.Property(p => p.Name)
                     .IsRequired()
                     .HasMaxLength(150);

              builder.Property(p => p.Description)
                     .HasMaxLength(500);

              builder.Property(p => p.Price)
                     .HasPrecision(18, 2);

              builder.HasOne<CompanyModel>()
                     .WithMany(c => c.Products)
                     .HasForeignKey(p => p.CompanyId);
       }
}
