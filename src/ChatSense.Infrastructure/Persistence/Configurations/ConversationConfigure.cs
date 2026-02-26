using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ConversationConfiguration : IEntityTypeConfiguration<ConversationModel>
{
       public void Configure(EntityTypeBuilder<ConversationModel> builder)
       {
              builder.ToTable("Conversations");

              builder.HasKey(c => c.Id);

              builder.Property(c => c.type)
                     .IsRequired();

              builder.Property(c => c.State)
                     .IsRequired();

              builder.HasOne<UserModel>()
                     .WithMany()
                     .HasForeignKey(c => c.UserId)
                     .IsRequired(false);

              builder.HasOne<CompanyModel>()
                     .WithMany()
                     .HasForeignKey(c => c.CompanyId);
       }
}
