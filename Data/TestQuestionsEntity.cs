using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TestQuestionsEntity/*' />
    public class TestQuestionsEntity
    {
        public int TestId { get; set; }
        public int QuestionId { get; set; }


        public TestEntity TestEntity { get; set; }
        public QuestionEntity QuestionEntity { get; set; }
                
    }
}
