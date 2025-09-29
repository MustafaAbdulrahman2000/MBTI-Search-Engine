using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Transfer/*" />
    public static class Transfer
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Create/*" />
        public static ITransferEntity Create(ITransfer transfer,IEnumerable<IDatabaseEntity> entities)
        {
            ITransfer transfer1 = transfer;

            return transfer1.Create(entities);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetrieveAll/*" />
        public static IEnumerable<ITransferEntity> RetrieveAll(ITransfer transfer)
        {
            ITransfer transfer1 = transfer;

            return transfer1.RetrieveAll();
        }
    }
}
