using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.DataTransfer
{
    /// <include file="Documentation/DataTransferDocumentation.xml" path='docs/members[@name="data-transfer"]/ComparisonsDataTransfer/*' />
    public class ComparisonsDataTransfer: ITransferEntity
    {
        public int ComparisonId { get; set; }
        public String ComparisonTitle { get; set; }
        public IEnumerable<TypeEntity> Types { get; set; }
        public IEnumerable<TypeComparisonDetailsEntity> ComparisonDetails { get; set; }
    }
}
