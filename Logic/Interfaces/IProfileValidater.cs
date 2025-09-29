using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/IProfileValidater/*' />
    public interface IProfileValidater
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_001/*' />
        public bool CheckRegisterationFields_001();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_002/*' />
        public bool CheckRegisterationFields_002();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_003/*' />
        public bool CheckRegisterationFields_003();

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_001/*' />
        public bool CheckProfileFields_001();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_002/*' />
        public bool CheckProfileFields_002();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_003/*' />
        public bool CheckProfileFields_003();

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_001/*' />
        public string ShowRegisterationMessage_001();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_002/*' />
        public string ShowRegisterationMessage_002();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_003/*' />
        public string ShowRegisterationMessage_003();

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_001/*' />
        public string ShowProfileMessage_001();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_002/*' />
        public string ShowProfileMessage_002();
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_003/*' />
        public string ShowProfileMessage_003();
    }
}
