using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryMS.DataAccess.ModelConfigurations
{
    public class BookEntityTypeConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(b => b.ISBN)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(b => b.PublishedDate)
                .IsRequired();
            builder.Property(b => b.AuthorId)
                .IsRequired();
            builder.Property(b => b.CategoryId)
                .IsRequired();
            builder.Property(b => b.CoverImage).IsRequired().HasMaxLength(500);
            builder.Property(b => b.Price)
                .IsRequired()
                .HasPrecision(18, 2);
            builder.Property(b=>b.Quantity).IsRequired();

            builder.HasOne(b => b.Author)
                .WithMany(b => b.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(b => b.Publisher)
                .WithMany(b=>b.Books)
                .HasForeignKey(b => b.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Category).WithMany(b=>b.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
