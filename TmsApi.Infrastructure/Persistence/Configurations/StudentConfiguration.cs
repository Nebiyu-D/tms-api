using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;
 
namespace TmsApi.Infrastructure.Persistence;
public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    
    public void Configure(EntityTypeBuilder<Student> b)
    {
        
        b.HasKey(s => s.Id);
        b.Property(s => s.Name).IsRequired().HasMaxLength(150);

        b.HasMany(s => s.Enrollments)
            .WithOne(e => e.Student)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade); // Delete student → delete their enrollments
    }
}
