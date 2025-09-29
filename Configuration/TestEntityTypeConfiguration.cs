using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TestEntityTypeConfiguration/*' />
    public class TestEntityTypeConfiguration : IEntityTypeConfiguration<TestEntity>
    {
        public void Configure(EntityTypeBuilder<TestEntity> builder)
        {
            builder.ToTable("PersonalityTest", "MBTI");

            builder.HasKey(k => k.TestId);

            builder.HasMany(e => e.UserProfiles)
                        .WithOne(e => e.TestEntity)
                        .HasForeignKey(e => e.TestId)
                        .IsRequired();

            builder.HasMany(e => e.TestQuestions)
                        .WithOne(e => e.TestEntity)
                        .HasForeignKey(e => e.TestId)
                        .IsRequired();
        }
    }
}
