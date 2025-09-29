using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.DataTransfer
{
    /// <include file="Documentation/DataTransferDocumentation.xml" path='docs/members[@name="data-transfer"]/TypeDataTransfer/*' />
    public class TypeDataTransfer: ITransferEntity
    {
        public int TypeId { get; set; }
        public String TypeCode { get; set; }
        public String TypeName { get; set; }
        public decimal TypeRate { get; set; }
        public decimal TypeMalesRate { get; set; }
        public decimal TypeFemalesRate { get; set; }
        public byte[] TypeIcon { get; set; }
        public String TypeDescription { get; set; }
        public String TypeAdvantages { get; set; }
        public String TypeDisadvantages { get; set; }
        public String TypeInRomance { get; set; }
        public String TypeInWork { get; set; }
        public String TypeInFriendship { get; set; }
        public String TypeInFamily { get; set; }
        public String TypeMatchingJobs { get; set; }
        public String TypeCharacters { get; set; }
        public String CategoryName { get; set; }
        public String CategoryColor { get; set; }

    }
}
