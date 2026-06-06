using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class DealerConfiguration : IEntityTypeConfiguration<Dealer>
{
    public void Configure(EntityTypeBuilder<Dealer> builder)
    {
        builder.ToTable("Dealers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Rating)
            .HasColumnType("decimal(3,2)");

       
        builder.HasOne(x => x.City)
            .WithMany(x => x.Dealers)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

     
        builder.HasMany(x => x.Cars)
            .WithOne(x => x.Dealer)
            .HasForeignKey(x => x.DealerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}