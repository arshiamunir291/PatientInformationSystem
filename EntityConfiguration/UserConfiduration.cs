using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientInformationSystem.Entities;

namespace PatientInformationSystem.EntityConfiguration
{
    public class UserConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__Users__3214EC07C7CC58D1");

            builder.HasIndex(e => e.Username, "UQ__Users__536C85E42CA71BBA").IsUnique();

            builder.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            builder.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);
        }
    }
}
