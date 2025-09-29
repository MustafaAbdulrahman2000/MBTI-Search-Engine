using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeComparisonDetailsEntity/*' />
    public class TypeComparisonDetailsEntity: IDatabaseEntity
    {
        public int ComparisonId { get; set; }
        public int TypeId { get; set; }
        
        
        public String ComparisonTypeOpinion { get; set; }


        public TypeComparisonEntity TypeComparison { get; set; }
        public TypeEntity TypeEntity { get; set; }
    }
}
