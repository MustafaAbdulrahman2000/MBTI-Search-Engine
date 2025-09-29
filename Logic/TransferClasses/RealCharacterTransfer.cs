using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.TransferClasses
{
    /// <include file="Documentation/TransferClassesDocumentation.xml" path='docs/members[@name="transfer"]/RealCharacterTransfer/*' />
    public class RealCharacterTransfer : ITransfer
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Create/*' />
        public ITransferEntity Create(IEnumerable<IDatabaseEntity> entities)
        {
            var entity1 = entities.ElementAt(0) as CharacterRealEntity;
            var entity2 = entities.ElementAt(1) as TypeEntity;

            var transfer = new RealCharacterDataTransfer
            {
                CharacterId = entity1.CharacterId,
                CharacterIcon = entity1.CharacterIcon,
                CharacterName = entity1.CharacterName,
                CharacterGender = entity1.CharacterGender,
                CharacterCategory = entity1.CharacterCategory,
                CharacterBirthPlace = entity1.CharacterBirthPlace,
                CharacterBirthDate = entity1.CharacterBirthDate,
                CharacterDieDate = entity1.CharacterDieDate,
                TypeCode = entity2.TypeCode
            };

            return transfer;
        }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAllTransfer/*' />
        public IEnumerable<ITransferEntity> RetrieveAll()
        {
            IDatabaseConnector db1 = new RealCharacterBehavior();
            IDatabaseConnector db2 = new TypeBehavior();

            var entities1 = db1.RetrieveAll() as IEnumerable<CharacterRealEntity>;
            var entities2 = db2.RetrieveAll() as IEnumerable<TypeEntity>;

            var transfers = new List<RealCharacterDataTransfer>();

            foreach (var entity in entities1)
            {
                var type = entities2.First(t => t.TypeId == entity.Type);

                var temp = Create(new List<IDatabaseEntity> { entity, type }) as RealCharacterDataTransfer;

                transfers.Add(temp);
            }

            return transfers;
        }
    }
}
