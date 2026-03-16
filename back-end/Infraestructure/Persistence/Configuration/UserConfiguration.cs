using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public sealed class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Usuarios", "app");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("IdUsuario");

        builder.Property(x => x.Name)
            .HasColumnName("Nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasColumnName("Apellido")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnName("CorreoElectronico")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.BirthDate)
            .HasColumnName("FechaNacimiento")
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnName("Telefono")
            .HasMaxLength(20);

        builder.Property(x => x.CountryCode)
            .HasColumnName("PaisResidenciaCodigo")
            .HasColumnType("char(3)")
            .IsRequired();

        builder.Property(x => x.WantsInformation)
            .HasColumnName("DeseaRecibirInfo")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnName("IsDeleted")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("UpdatedAt");

        builder.Property(x => x.DeletedAt)
            .HasColumnName("DeletedAt");

        builder.HasMany(x => x.Activities)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .HasPrincipalKey(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
