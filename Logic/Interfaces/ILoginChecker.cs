using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.Interfaces
{
    /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ILoginChecker/*' />
    public interface ILoginChecker
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserNameExistence/*' />
        bool CheckUserNameExistence(string userName);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserPasswordExistence/*' />
        bool CheckUserPasswordExistence(string userPassword);
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserInformationUpdated/*' />
        bool CheckUserInformationUpdated(string userName, string userPassword);
    }
}
