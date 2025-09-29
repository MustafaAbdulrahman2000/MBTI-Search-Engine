using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/IValidater/*' />
    public interface IValidater
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckAttribute/*' />
        public bool CheckAttribute(String attribute, int length);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRecord/*' />
        public bool CheckRecord();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Check/*' />
        public String Check();
    }
}
