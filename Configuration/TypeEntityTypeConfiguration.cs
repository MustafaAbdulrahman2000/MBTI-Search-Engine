using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/TypeEntityTypeConfiguration/*' />
    public class TypeEntityTypeConfiguration : IEntityTypeConfiguration<TypeEntity>
    {
        public void Configure(EntityTypeBuilder<TypeEntity> builder)
        {
            builder.ToTable("MBTIType", "MBTI");

            builder.HasKey(k => k.TypeId);

            builder.HasOne(e => e.TypeDetails)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey<TypeDetailsEntity>()
                        .IsRequired();

            builder.HasMany(e => e.UserProfiles)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey(e => e.TypeId)
                        .IsRequired();

            builder.HasMany(e => e.Tests)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey(e => e.TestResult)
                        .IsRequired();

            builder.HasMany(e => e.TypeComparisonDetails)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey(e => e.TypeId)
                        .IsRequired();

            builder.HasMany(e => e.TypeMatchers1)
                        .WithOne(e => e.Type1)
                        .HasForeignKey(e => e.TypeId)
                        .IsRequired();

            builder.HasMany(e => e.TypeMatchers2)
                        .WithOne(e => e.Type2)
                        .HasForeignKey(e => e.TypeMatcherId)
                        .IsRequired();

            builder.HasMany(e => e.RealCharacters)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey(e => e.Type)
                        .IsRequired();

            builder.HasMany(e => e.FictionalCharacters)
                        .WithOne(e => e.TypeEntity)
                        .HasForeignKey(e => e.Type)
                        .IsRequired();
        }
    }
}
