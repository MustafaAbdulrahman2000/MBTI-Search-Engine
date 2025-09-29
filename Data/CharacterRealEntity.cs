using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Data
{
    /// <include file="Documentation/DataEntitiesDocumentation.xml" path='docs/members[@name="data"]/CharacterRealEntity/*' />
    public class CharacterRealEntity: IDatabaseEntity, IValidaterEntity
    {
        public int CharacterId { get; set; }
        public String CharacterName { get; set; }
        public String CharacterGender { get; set; }
        public DateTime CharacterBirthDate { get; set; }
        public DateTime CharacterDieDate { get; set; }
        public String CharacterBirthPlace { get; set; }
        public String CharacterCategory { get; set; }
        public byte[] CharacterIcon { get; set; }

        [Column("CharacterType")]
        public int Type { get; set; }


        public TypeEntity TypeEntity { get; set; }
    }
}
