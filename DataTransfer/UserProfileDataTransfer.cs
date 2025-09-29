using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.DataTransfer
{
    /// <include file="Documentation/DataTransferDocumentation.xml" path='docs/members[@name="data-transfer"]/UserProfileDataTransfer/*' />
    public class UserProfileDataTransfer: ITransferEntity
    {
        public int UserId { get; set; }
        public String UserRealName { get; set; }
        public DateTime UserBirthDate { get; set; }
        public String UserEmail { get; set; }
        public String UserPhone { get; set; }
        public String UserGender { get; set; }
        public String UserAddress { get; set; }
        public String UserEducation { get; set; }
        public String UserJobTitle { get; set; }
        public String UserMaritalStatus { get; set; }
        public String UserAccountName { get; set; }
        public String UserAccountPassword { get; set; }
        public int TestId { get; set; }
        public int TypeId { get; set; }
    }
}
