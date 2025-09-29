using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TypeComparisonEntityTypeConfiguration/*' />
    public class TypeComparisonEntityTypeConfiguration : IEntityTypeConfiguration<TypeComparisonEntity>
    {
        public void Configure(EntityTypeBuilder<TypeComparisonEntity> builder)
        {
            builder.ToTable("TypeComparison", "MBTI");

            builder.HasKey(k => k.ComparisonId);

            builder.HasMany(e => e.ComparisonDetails)
                        .WithOne(e => e.TypeComparison)
                        .HasForeignKey(e => e.ComparisonId)
                        .IsRequired();
        }
    }
}
