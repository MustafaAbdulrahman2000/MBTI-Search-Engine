using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/TypeConfigurationDocumentation.xml" path='docs/members[@name="configuration"]/CharacterFictionalEntityTypeConfiguration/*' />
    public class CharacterFictionalEntityTypeConfiguration : IEntityTypeConfiguration<CharacterFictionalEntity>
    {
        public void Configure(EntityTypeBuilder<CharacterFictionalEntity> builder)
        {
            builder.ToTable("FictionalCharacter", "MBTI");

            builder.HasKey(k => k.CharacterId);

            builder.Property(p => p.CharacterIcon).HasMaxLength(int.MaxValue);
        }
    }
}
