using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeDetailsEntity/*' />
    public class TypeDetailsEntity: IDatabaseEntity
    {
        public int TypeDetailsId { get; set; }
        public String TypeDescription { get; set; }
        public String TypeAdvantages { get; set; }
        public String TypeDisadvantages { get; set; }
        public String TypeInRomance { get; set; }
        public String TypeInWork { get; set; }
        public String TypeInFriendship { get; set; }
        public String TypeInFamily { get; set; }
        public String TypeMatchingJobs { get; set; }
        public String TypeCharacters { get; set; }


        public TypeEntity TypeEntity { get; set; }
    }
}
