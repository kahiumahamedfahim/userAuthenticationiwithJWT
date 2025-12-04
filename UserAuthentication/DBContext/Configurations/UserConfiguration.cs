using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserAuthentication.Entity;

namespace UserAuthentication.DBContext.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.HasIndex(u=>u.UserId)
                .IsUnique();
            builder.HasIndex(u=>u.UserName)
                .IsUnique();
            builder.Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(30);
            builder.Property(u => u.PasswordHash)
                .IsRequired();
            builder.Property(u=>u.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired();
    }
    }
}
