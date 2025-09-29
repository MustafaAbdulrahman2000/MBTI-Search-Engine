using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ITransfer/*' />
    public interface ITransfer
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Create/*' />
        public ITransferEntity Create(IEnumerable<IDatabaseEntity> entities);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAllTransfer/*' />
        public IEnumerable<ITransferEntity> RetrieveAll();

    }
}
