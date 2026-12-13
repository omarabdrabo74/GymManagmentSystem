using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC05.Enteties;

namespace MVC05.Configurations
{
    public class GymUserConfigurations<Tuser> : IEntityTypeConfiguration<Tuser> where Tuser : GymUser
    {
        public void Configure(EntityTypeBuilder<Tuser> builder)
        {
            builder.Property(u => u.Name).HasColumnType("varchar(50)");
            builder.Property(u => u.Email).HasColumnType("varchar(100)");
            builder.Property(u => u.Phone).HasColumnType("varchar(11)");
            builder.ComplexProperty(u => u.Address);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_EmailConstraint", "Email like '_%@_%._%' ");
                x.HasCheckConstraint("Ck_PhoneConstraint", "len(phone)=11 and phone like '011%' or phone like '012%' or phone like '010%' or phone like '015%'");
            });
        }
    }
}
