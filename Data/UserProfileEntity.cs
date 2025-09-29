using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/UserProfileEntity/*' />
    public class UserProfileEntity: IDatabaseEntity, IValidaterEntity
    {
        public int UserId { get; set; }
        public String UserRealName { get; set; }
        public DateTime UserBirthDate { get; set; }
        public String UserPhone { get; set; }
        public String UserEmail { get; set; }
        public String UserGender { get; set; }
        public String UserAddress { get; set; }
        public String UserEducation { get; set; }
        public String UserJobTitle { get; set; }
        public String UserMaritalStatus { get; set; }
        
        
        public int TestId { get; set; }
        public int TypeId { get; set; }


        public UserAccountEntity UserAccount { get; set; } = null!;
        public UserRatioEntity UserRatio { get; set; } = null!;
        public TestEntity TestEntity { get; set; } = null!;
        public TypeEntity TypeEntity { get; set; } = null!;
    }
}
