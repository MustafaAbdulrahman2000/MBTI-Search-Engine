using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeComparisonEntity/*' />
    public class TypeComparisonEntity: IDatabaseEntity, IValidaterEntity
    {
        public int ComparisonId { get; set; }
        public String ComparisonTitle { get; set; }


        public ICollection<TypeComparisonDetailsEntity> ComparisonDetails { get; set; } = new List<TypeComparisonDetailsEntity>();  
    }
}
