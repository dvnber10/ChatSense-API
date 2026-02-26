using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CompanyConfiguration : IEntityTypeConfiguration<CompanyModel>
{
       public void Configure(EntityTypeBuilder<CompanyModel> builder)
       {
              builder.ToTable("Companies");

              builder.HasKey(c => c.Id);

              builder.Property(c => c.Name)
                     .IsRequired()
                     .HasMaxLength(120);

              builder.Property(c => c.WhatsappNumber)
                     .IsRequired()
                     .HasMaxLength(20);
              builder.Property(c => c.WhatsAppPhoneNumberId)
                     .IsRequired(false)
                     .HasMaxLength(120);

              builder.Property(c => c.Description)
                     .HasMaxLength(500);

              builder.HasOne(c => c.User)
                     .WithMany(u => u.Companies)
                     .HasForeignKey(c => c.UserId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasMany(c => c.Products)
                     .WithOne()
                     .HasForeignKey(p => p.CompanyId);

       }
}
