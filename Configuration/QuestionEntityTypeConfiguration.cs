using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/QuestionEntityTypeConfiguration/*' />
    public class QuestionEntityTypeConfiguration: IEntityTypeConfiguration<QuestionEntity>
    {
        public void Configure(EntityTypeBuilder<QuestionEntity> builder)
        {
            builder.ToTable("PersonalityQuestion", "MBTI");

            builder.HasKey(k => k.QuestionId);

            builder.HasMany(e => e.TestQuestions)
                        .WithOne(e => e.QuestionEntity)
                        .HasForeignKey(e => e.QuestionId)
                        .IsRequired();
        }
    }
}
