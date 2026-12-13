using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC05.Enteties;

namespace MVC05.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public new  void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(b => b.CreatedAt).HasColumnName("JoinDate").HasDefaultValueSql("GetDate()");
          base.Configure(builder);
        }
    }
}
