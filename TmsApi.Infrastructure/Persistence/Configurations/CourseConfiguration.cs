using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;
public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> b)
    {
        b.HasKey(c => c.Id);
        b.Property(c=> c.Code).IsRequired().HasMaxLength(50);
        b.Property(c => c.Title).IsRequired().HasMaxLength(200);
        b.HasIndex(c => c.Code).IsUnique();

        b.HasMany(c => c.Enrollments)
            .WithOne(e => e.Course)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict); // Can't delete a course with active enrollments
    }
}