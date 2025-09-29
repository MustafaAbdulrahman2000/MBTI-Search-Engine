using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeMatcherEntity/*' />
    public class TypeMatcherEntity
    {
        public int TypeId { get; set; }
        public int TypeMatcherId { get; set; }


        public TypeEntity Type1 { get; set; }
        public TypeEntity Type2 { get; set; }
    }
}
