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
    /// <include file="Documentation/TransferClassesDocumentation.xml" path='docs/members[@name="transfer"]/TypeComparisonTransfer/*' />
    public class TypeComparisonTransfer : ITransfer
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Create/*' />
        public ITransferEntity Create(IEnumerable<IDatabaseEntity> entities)
        {
            var entity1 = entities.ElementAt(0) as List<TypeEntity>;
            var entity2 = entities.ElementAt(1) as TypeComparisonEntity;
            var entity3 = entities.ElementAt(2) as List<TypeComparisonDetailsEntity>;

            var transfer = new ComparisonsDataTransfer
            {
                ComparisonId = entity2.ComparisonId,
                ComparisonTitle = entity2.ComparisonTitle,
                Types = entity1,
                ComparisonDetails = entity3
            };

            return transfer;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAllTransfer/*' />
        public IEnumerable<ITransferEntity> RetrieveAll()
        {
            IDatabaseConnector db1 = new TypeBehavior();
            IDatabaseConnector db2 = new ComparisonBehavior();
            IDatabaseConnector db3 = new TypeComparisonDetailsBehavior();

            var entities1 = db1.RetrieveAll() as IEnumerable<TypeEntity>;
            var entities2 = db2.RetrieveAll() as IEnumerable<TypeComparisonEntity>;
            var entities3 = db3.RetrieveAll() as IEnumerable<TypeComparisonDetailsEntity>; 

            var transfers = new List<ComparisonsDataTransfer>();

            foreach (var entity in entities2)
            {
                var details = entities3.Where(d=>d.ComparisonId == entity.ComparisonId).ToList();
                var type = entities1;



                var temp = new ComparisonsDataTransfer()
                {
                    ComparisonId = entity.ComparisonId,
                    ComparisonTitle = entity.ComparisonTitle,
                    ComparisonDetails = details,
                    Types = type
                };

                transfers.Add(temp);
            }

            return transfers;
        }
    }
}
