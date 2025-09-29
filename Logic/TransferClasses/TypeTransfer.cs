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
    /// <include file="Documentation/TransferClassesDocumentation.xml" path='docs/members[@name="transfer"]/TypeTransfer/*' />
    public class TypeTransfer : ITransfer
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Create/*' />
        public ITransferEntity Create(IEnumerable<IDatabaseEntity> entities)
        {
            var entity1 = entities.ElementAt(0) as TypeEntity;
            var entity2 = entities.ElementAt(1) as TypeDetailsEntity;
            var entity3 = entities.ElementAt(2) as TypeCategoryEntity;

            var transfer = new TypeDataTransfer
            {
                TypeId = entity1.TypeId,
                TypeCode = entity1.TypeCode,
                TypeName = entity1.TypeName,
                TypeRate = entity1.TypeRate,
                TypeMalesRate = entity1.TypeMalesRate,
                TypeFemalesRate = entity1.TypeFemalesRate,
                TypeIcon = entity1.TypeIcon,
                TypeDescription = entity2.TypeDescription,
                TypeAdvantages = entity2.TypeAdvantages,
                TypeDisadvantages = entity2.TypeDisadvantages,
                TypeInFamily = entity2.TypeInFamily,
                TypeInRomance = entity2.TypeInRomance,
                TypeInFriendship = entity2.TypeInFriendship,
                TypeInWork = entity2.TypeInWork,
                TypeMatchingJobs = entity2.TypeMatchingJobs,
                TypeCharacters = entity2.TypeCharacters,
                CategoryName = entity3.CategoryName,
                CategoryColor = entity3.CategoryColor
            };

            return transfer;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAllTransfer/*' />
        public IEnumerable<ITransferEntity> RetrieveAll()
        {
            IDatabaseConnector db1 = new TypeBehavior();
            IDatabaseConnector db2 = new TypeDetailsBehavior();
            IDatabaseConnector db3 = new TypeCategoryBehavior();

            var entities1 = db1.RetrieveAll() as IEnumerable<TypeEntity>;
            var entities2 = db2.RetrieveAll() as IEnumerable<TypeDetailsEntity>;
            var entities3 = db3.RetrieveAll() as IEnumerable<TypeCategoryEntity>;

            var transfers = new List<TypeDataTransfer>();

            foreach (var entity in entities1)
            {
                var details = entities2.ElementAt(entity.TypeId - 1);
                var category = entities3.First(c => c.CategoryId == entity.TypeCategoryId);

                var entities = new List<IDatabaseEntity> { entity, details, category };

                var temp = Create(entities) as TypeDataTransfer;

                transfers.Add(temp);
            }

            return transfers;
        }
    }
}
