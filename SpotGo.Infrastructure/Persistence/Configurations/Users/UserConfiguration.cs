using Microsoft.EntityFrameworkCore;
using SpotGo.Domain.Users;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpotGo.Domain.Users.ValueObjects;


namespace SpotGo.Infrastructure.Persistence.Configurations.Users
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.Property(u => u.Email)
                .HasConversion(
                    email => email.Value,
                    value => Email.Create(value).Value)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(u => u.Password)
                .HasConversion(
                    password => password.Value,
                    value => Password.CreateFromHash(value).Value)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.Role)
                .HasColumnName("Role")
                .HasConversion<string>();

            builder.Property(u => u.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("created_at")
                .IsRequired();
            


        }
    }
}
