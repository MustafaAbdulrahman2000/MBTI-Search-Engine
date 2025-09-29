using MBTI_Search_Engine.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Configuration
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/UserRatioEntityTypeConfiguration/*' />
    public class UserRatioEntityTypeConfiguration : IEntityTypeConfiguration<UserRatioEntity>
    {
        public void Configure(EntityTypeBuilder<UserRatioEntity> builder)
        {
            builder.ToTable("Ratio", "MBTI");

            builder.HasKey(k => k.RatioId);
        }
    }
}
