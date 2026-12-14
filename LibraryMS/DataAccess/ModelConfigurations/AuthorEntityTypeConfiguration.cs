using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.DataAccess.ModelConfigurations
{
    public class AuthorEntityTypeConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(a => a.Bio)
                .HasMaxLength(500);

           
        }
    }
}
