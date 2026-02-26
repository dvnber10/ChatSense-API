using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderConfiguration : IEntityTypeConfiguration<OrderModel>
{
       public void Configure(EntityTypeBuilder<OrderModel> builder)
       {
              builder.ToTable("Orders");

              builder.HasKey(o => o.Id);

              builder.Property(o => o.TotalAmount)
                     .HasPrecision(18, 2);

              builder.Property(o => o.Status)
                     .IsRequired();

              builder.HasOne(o => o.User)
                     .WithMany()
                     .HasForeignKey(o => o.UserId);
              builder.HasOne(o => o.Company)
                     .WithMany()
                     .HasForeignKey(o => o.CompanyId);
       }
}
