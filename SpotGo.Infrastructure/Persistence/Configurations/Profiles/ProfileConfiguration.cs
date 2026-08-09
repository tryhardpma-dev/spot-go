using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpotGo.Domain.Profiles;
using SpotGo.Domain.Profiles.ValueObjects;
using SpotGo.Domain.Users;

namespace SpotGo.Infrastructure.Persistence.Configurations.Profiles
{
    public sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.ToTable("profiles");

            builder.HasKey(p => p.Id);

            builder.HasOne<User>()             
                .WithOne()                     
                .HasForeignKey<Profile>(p => p.UserId) 
                .OnDelete(DeleteBehavior.Cascade);    

            builder.HasIndex(p => p.UserId)
                .IsUnique();

            builder.OwnsOne(p => p.FullName, fullnameBuilder =>
            {
                fullnameBuilder.Property(fn => fn.FirstName)
                    .HasColumnName("first_name")
                    .HasMaxLength(25)
                    .IsRequired();

                fullnameBuilder.Property(fn => fn.LastName)
                    .HasColumnName("last_name")
                    .HasMaxLength(25)
                    .IsRequired();
            });

            builder.Property(p => p.PhoneNumber)
                .HasConversion(
                    phoneNumber => phoneNumber.Value,
                    value => PhoneNumber.Create(value).Value)
                .HasMaxLength(15)
                .IsRequired();

            builder.OwnsOne(p => p.Region, regionBuilder =>
            {
                regionBuilder.Property(r => r.City)
                    .HasColumnName("city")
                    .HasMaxLength(50)
                    .IsRequired();

                regionBuilder.Property(r => r.Country)
                    .HasColumnName("country")
                    .HasMaxLength(50)
                    .IsRequired();
            });
        }
    }
}
