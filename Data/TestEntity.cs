using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/TestEntity/*' />
    public class TestEntity 
    {
        public int TestId { get; set; }
        public int TestResult { get; set; }


        public TypeEntity TypeEntity { get; set; }


        public ICollection<UserProfileEntity> UserProfiles { get; set; } = new List<UserProfileEntity>();
        public ICollection<TestQuestionsEntity> TestQuestions { get; set; } = new List<TestQuestionsEntity>();
    }
}
