using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeEntity/*' />
    public class TypeEntity: IDatabaseEntity
    {
        public int TypeId { get; set; }
        public String TypeCode { get; set; }
        public String TypeName { get; set; }
        public decimal TypeRate { get; set; }
        public decimal TypeMalesRate { get; set; }
        public decimal TypeFemalesRate { get; set; }
        public byte[] TypeIcon { get; set; }


        public int TypeCategoryId { get; set; }


        public TypeCategoryEntity TypeCategory { get; set; }
        public TypeDetailsEntity TypeDetails { get; set; }


        public ICollection<UserProfileEntity> UserProfiles { get; set; } = new List<UserProfileEntity>();
        public ICollection<TypeComparisonDetailsEntity> TypeComparisonDetails { get; set; } = new List<TypeComparisonDetailsEntity>();
        public ICollection<TypeMatcherEntity> TypeMatchers1 { get; set; } = new List<TypeMatcherEntity>();
        public ICollection<TypeMatcherEntity> TypeMatchers2 { get; set; } = new List<TypeMatcherEntity>();
        public ICollection<CharacterRealEntity> RealCharacters { get; set; } = new List<CharacterRealEntity>();
        public ICollection<CharacterFictionalEntity> FictionalCharacters { get; set; } = new List<CharacterFictionalEntity>();
        public ICollection<TestEntity> Tests { get; set; } = new List<TestEntity>();
    }
}
