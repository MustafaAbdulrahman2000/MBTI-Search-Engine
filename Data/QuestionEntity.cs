using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/QuestionEntity/*' />
    public class QuestionEntity: IDatabaseEntity
    {
        public int QuestionId { get; set; }
        public String QuestionTitle { get; set; }
        public String QuestionFirstAnswer { get; set; }
        public String QuestionSecondAnswer { get; set; }


        public ICollection<TestQuestionsEntity> TestQuestions { get; set; } = new  List<TestQuestionsEntity>();
    }
}
