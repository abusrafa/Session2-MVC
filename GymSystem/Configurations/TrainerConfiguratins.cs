using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class TrainerConfiguratins: GymUserConfiguratins<Trainer>, IEntityTypeConfiguration<Trainer>
    {

        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }


    }
}
