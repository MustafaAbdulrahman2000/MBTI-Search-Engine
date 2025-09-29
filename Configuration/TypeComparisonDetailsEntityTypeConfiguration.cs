using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TypeComparisonDetailsEntityTypeConfiguration/*' />
    public class TypeComparisonDetailsEntityTypeConfiguration : IEntityTypeConfiguration<TypeComparisonDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<TypeComparisonDetailsEntity> builder)
        {
            builder.ToTable("ComparisonDetails", "MBTI");

            builder.HasKey(k => new { k.TypeId, k.ComparisonId });
        }
    }
}
