using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC05.Enteties;

namespace MVC05.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(b => b.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_CapacityConstraint", "Capacity between 1 and 25");
                x.HasCheckConstraint("Ck_EndDate", "EndDate > StartDate");

            });
            builder.HasOne(b => b.trainer)
                .WithMany(b => b.sessions)
                .HasForeignKey(b => b.trainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
