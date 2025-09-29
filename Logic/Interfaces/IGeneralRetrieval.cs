using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/IGeneralRetrieval/*' />
    public interface IGeneralRetrieval
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId();

    }
}
