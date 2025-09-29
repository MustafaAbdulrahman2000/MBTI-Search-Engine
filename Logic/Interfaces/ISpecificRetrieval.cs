using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ISpecificRetrieval/*' />
    public interface ISpecificRetrieval
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Retrieve/*' />
        public IDatabaseEntity Retrieve(int id1, int id2);
    }
}
