using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC05.Enteties;

namespace MVC05.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(b => b.CreatedAt).HasDefaultValueSql("Getdate()");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_DurationConstraint", "DurationDays between 1 and 365");
            });
        }
    }
}
