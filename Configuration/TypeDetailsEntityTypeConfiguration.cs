using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TypeDetailsEntityTypeConfiguration/*' />
    public class TypeDetailsEntityTypeConfiguration : IEntityTypeConfiguration<TypeDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<TypeDetailsEntity> builder)
        {
            builder.ToTable("MBTITypeDetails", "MBTI");

            builder.HasKey(k => k.TypeDetailsId);
        }
    }
}
