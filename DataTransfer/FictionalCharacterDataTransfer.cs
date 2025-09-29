using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.DataTransfer
{
    /// <include file="Documentation/DataTransferDocumentation.xml" path='docs/members[@name="data-transfer"]/FictionalCharacterDataTransfer/*' />
    public class FictionalCharacterDataTransfer: ITransferEntity
    {
        public int CharacterId { get; set; }
        public byte[] CharacterIcon { get; set; }
        public String CharacterName { get; set; }
        public String CharacterGender { get; set; }
        public String CharacterAnimeName { get; set; }
        public String TypeCode { get; set; }
    }
}
