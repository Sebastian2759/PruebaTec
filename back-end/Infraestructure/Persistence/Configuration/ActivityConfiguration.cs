using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configuration
{
    public sealed class ActivityConfiguration : IEntityTypeConfiguration<ActivityEntity>
    {
        public void Configure(EntityTypeBuilder<ActivityEntity> builder)
        {
            builder.ToTable("Actividades", "audit");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IdActividad");

            builder.Property(x => x.CreateDate)
                .HasColumnName("CreateDate")
                .IsRequired();

            builder.Property(x => x.UserId)
                .HasColumnName("IdUsuario")
                .IsRequired();

            builder.Property(x => x.Activity)
                .HasColumnName("Actividad")
                .HasMaxLength(200)
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany(x => x.Activities)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
