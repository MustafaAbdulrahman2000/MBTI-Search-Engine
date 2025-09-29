using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.DataTransfer
{
    /// <include file="Documentation/DataTransferDocumentation.xml" path='docs/members[@name="data-transfer"]/QuestionDataTransfer/*' />
    public class QuestionDataTransfer: ITransferEntity
    {
        public int QuestionId { get; set; }
        public String QuestionTitle { get; set; }
        public String QuestionFirstAnswer { get; set; }
        public String QuestionSecondAnswer { get; set; }
        public String UserAnswer { get; set; }
    }
}
