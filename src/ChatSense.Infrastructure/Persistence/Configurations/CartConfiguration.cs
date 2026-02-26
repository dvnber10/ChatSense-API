using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CartConfiguration : IEntityTypeConfiguration<CartModel>
{
    public void Configure(EntityTypeBuilder<CartModel> builder)
    {
        builder.ToTable("Carts");

        builder.HasKey(c => c.Id);

        builder.HasMany(c => c.Items)
               .WithOne()
               .HasForeignKey(i => i.Id)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
