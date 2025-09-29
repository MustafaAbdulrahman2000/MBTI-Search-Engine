using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Enums
{
    /// <include file="Documentation/EnumsDocumentation.xml" path='docs/members[@name="enums"]/RegisterationErrorsEnum/*' />
    public enum RegisterationErrorsEnum
    {
        UserNameError = 1,
        UserPhoneError,
        UserEmailError,
        UserAddressError,
        UserGenderError,
        UserEducationError,
        UserJobTitleError,
        UserMaritalStatusError,
        UserAccountError
    }
}
