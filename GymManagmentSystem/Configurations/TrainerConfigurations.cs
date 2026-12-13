using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC05.Enteties;

namespace MVC05.Configurations
{
    public class TrainerConfigurations :GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new  void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(b => b.CreatedAt).HasColumnName("HireDate").HasDefaultValueSql("Getdate()");
        base.Configure(builder);
        }
    }
}
