using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientInformationSystem.Entities;

namespace PatientInformationSystem.EntityConfiguration
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {

            builder.HasKey(b => b.PatientId);
            builder.ToTable("Patient");
            builder.Property(b => b.PatientId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PatientID");
            builder.Property(b => b.City)
                     .HasMaxLength(50)
                     .IsUnicode(false);
            builder.Property(b => b.Email)
                     .HasMaxLength(255)
                     .IsUnicode(false);
            builder.Property(b => b.FirstName)
                     .HasMaxLength(50)
                     .IsUnicode(false);
            builder.Property(b => b.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            builder.Property(b => b.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            builder.Property(b => b.PatientId)
                .ValueGeneratedOnAdd()
                .HasColumnName("PatientID");
            builder.Property(b => b.PhoneNumber)
                .HasMaxLength(15)
                .IsUnicode(false);
        }

    }
}
