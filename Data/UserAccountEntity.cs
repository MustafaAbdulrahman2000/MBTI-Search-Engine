using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/UserAccountEntity/*' />
    public class UserAccountEntity: IDatabaseEntity, IValidaterEntity
    {
        public int UserAccountId { get; set; }
        public String UserAccountName { get; set; }
        public String UserAccountPassword { get; set; }


        public UserProfileEntity UserProfile { get; set; }
    }
}
