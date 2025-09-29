using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TypeCategoryEntityTypeConfiguration/*' />
    public class TypeCategoryEntityTypeConfiguration : IEntityTypeConfiguration<TypeCategoryEntity>
    {
        public void Configure(EntityTypeBuilder<TypeCategoryEntity> builder)
        {
            builder.ToTable("TypeCategory", "MBTI");

            builder.HasKey(k => k.CategoryId);

            builder.HasMany(e => e.TypeEntities)
                        .WithOne(e => e.TypeCategory)
                        .HasForeignKey(e => e.TypeCategoryId)
                        .IsRequired();
        }
    }
}
