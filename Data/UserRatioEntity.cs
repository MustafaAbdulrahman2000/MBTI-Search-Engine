using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/UserRatioEntity/*' />
    public class UserRatioEntity :IDatabaseEntity, IValidaterEntity
    {
        public int RatioId { get; set; }
        public decimal IRatio { get; set; }
        public decimal ERatio { get; set; }
        public decimal NRatio { get; set; }
        public decimal SRatio { get; set; }
        public decimal TRatio { get; set; }
        public decimal FRatio { get; set; }
        public decimal JRatio { get; set; }
        public decimal PRatio { get; set; }

        public UserProfileEntity UserProfile { get; set; } = null!;
    }
   
}
