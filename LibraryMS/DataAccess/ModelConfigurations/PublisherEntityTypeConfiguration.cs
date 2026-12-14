

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.DataAccess.ModelConfigurations
{
    public class PublisherEntityTypeConfiguration : IEntityTypeConfiguration<Publisher>
    {
        public void Configure(EntityTypeBuilder<Publisher> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(p => p.Address)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(p => p.country).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(20);
            
        }
    }
}
