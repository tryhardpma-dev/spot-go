using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpotGo.Domain.Gatherings;
using SpotGo.Domain.Gatherings.ValueObjects;
using SpotGo.Domain.Users;


namespace SpotGo.Infrastructure.Persistence.Configurations.Gatherings
{
    public class GatheringConfiguration : IEntityTypeConfiguration<Gathering>
    {
        public void Configure(EntityTypeBuilder<Gathering> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.CreatorId)
                .IsRequired();

            builder.Property(g => g.Title)
                .HasConversion(
                    title => title.Value,
                    value => Title.Create(value).Value)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(g => g.Description)
                .HasConversion(
                    description => description.Value,
                    value => Description.Create(value).Value)
                .IsRequired();

            builder.Property(g => g.Capacity)
                .HasConversion(
                    capacity => capacity.Value,
                    value => Capacity.Create(value).Value)
                .IsRequired();

            builder.OwnsOne(g => g.GeoPosition, geoBuilder =>
            {
                geoBuilder.Property(gp => gp.Latitude)
                    .HasColumnName("latitude")
                    .IsRequired();

                geoBuilder.Property(gp => gp.Longitude)
                    .HasColumnName("longitude")
                    .IsRequired();
            });

            builder.OwnsOne(g => g.GatheringPeriod, periodBuilder =>
            {
                periodBuilder.Property(pb => pb.Start)
                    .HasColumnName("StartGathering")
                    .IsRequired();

                periodBuilder.Property(pb => pb.End)
                    .HasColumnName("EndGathering")
                    .IsRequired();
            });

            builder.Property(g => g.Status)
                  .HasConversion<string>()
                  .IsRequired();

            builder.HasMany(g => g.JoinRequests)
                .WithOne()
                .HasForeignKey("GatheringId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(g => g.JoinRequests)
                .HasField("_joinRequests")
                .UsePropertyAccessMode(PropertyAccessMode.Field);


            builder.OwnsMany(g => g.Members, m =>
            {
                m.ToTable("GatheringMembers");

                m.WithOwner()
                    .HasForeignKey("GatheringId");

                m.Property(x => x.UserId)
                    .HasColumnName("UserId")
                    .IsRequired();

                m.HasKey("GatheringId", "UserId");

                m.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Navigation(g => g.Members)
                .HasField("_members")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

        }
    }
}
