using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpotGo.Domain.Gatherings;
using SpotGo.Domain.Gatherings.ValueObjects;
using SpotGo.Domain.Users;

namespace SpotGo.Infrastructure.Persistence.Configurations.Gatherings
{
    public class JoinRequestConfiguration : IEntityTypeConfiguration<JoinRequest>
    {
        public void Configure(EntityTypeBuilder<JoinRequest> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Note)
                .HasConversion(
                    note => note.Value, 
                    value => Note.Create(value).Value)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(p => p.Status)
                .HasConversion<string>();

            builder.Property(p => p.RequestedAt)
                .IsRequired();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
