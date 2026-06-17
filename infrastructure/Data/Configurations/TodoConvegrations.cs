using Domin.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace infrastructure.Data.Configuration
{
 public class TodoConfigurations : IEntityTypeConfiguration<Todo>
 {
  public void Configure(EntityTypeBuilder<Todo> builder)
  {
    builder.ToTable("Todos");
     builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired();

  }
 }


}