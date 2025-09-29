using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TypeCategoryEntity/*' />
    public class TypeCategoryEntity: IDatabaseEntity
    {
        public int CategoryId { get; set; }
        public String CategoryName { get; set; }
        public String CategoryColor { get; set; }


        public ICollection<TypeEntity> TypeEntities { get; set; } = new List<TypeEntity>();
    }
}
