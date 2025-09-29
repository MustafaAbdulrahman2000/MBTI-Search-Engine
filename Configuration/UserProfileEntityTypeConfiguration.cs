using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/UserProfileEntityTypeConfiguration/*' />
    public class UserProfileEntityTypeConfiguration : IEntityTypeConfiguration<UserProfileEntity>
    {
        public void Configure(EntityTypeBuilder<UserProfileEntity> builder)
        {
            builder.ToTable("UserProfile", "MBTI");

            builder.HasKey(k => k.UserId);

            builder.HasOne(e => e.UserAccount)
                        .WithOne(e => e.UserProfile)
                        .HasForeignKey<UserAccountEntity>()
                        .IsRequired();

            builder.HasOne(e => e.UserRatio)
                        .WithOne(e => e.UserProfile)
                        .HasForeignKey<UserRatioEntity>()
                        .IsRequired();
        }
    }
}
