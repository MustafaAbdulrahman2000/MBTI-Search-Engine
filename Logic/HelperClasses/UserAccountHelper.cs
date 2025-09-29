using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.HelperClasses
{
    /// <include file="Documentation/HelperClassesDocumentation.xml" path='docs/members[@name="helper-classes"]/UserAccountHelper/*' />
    public class UserAccountHelper : IValidater, ISpecificValidater2
    {
        private UserAccountEntity _entity;
        private int _error = 0;

        public UserAccountHelper(UserAccountEntity entity)
        {
            _entity = entity;
        }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckPassword/*' />
        public bool CheckPassword(string password)
        {
            // number validation
            // semantic validation
            int numberCount = 0;
            int letterCount = 0;

            bool validation1;
            bool validation2;
            bool validation3;
            bool validation4;

            if (password.Length < 8)
                return false;

            foreach (var letter in password)
            {
                validation1 = (letter >= 'a' && letter <= 'z');
                validation2 = (letter >= 'A' && letter <= 'Z');
                validation3 = (letter == '@' || letter == '$' || letter == '%' || letter == '^' || letter == '&' || letter == '*' || letter == '_' || letter == '-');
                validation4 = (letter >= '0' && letter <= '9');

                if (!(validation1 || validation2 || validation3 || validation4))
                    return false;

                if (validation1 || validation2)
                    letterCount++;

                if (validation4)
                    numberCount++;
            }

            if (numberCount == 0 || letterCount == 0)
                return false;

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckAttribute/*' />
        public bool CheckAttribute(string attribute, int length)
        {
            // null validation
            if (attribute is null)
                return false;
            // empty validation
            if (attribute == "")
                return false;
            // length validation
            if (attribute.Length > length)
                return false;

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRecord/*' />
        public bool CheckRecord()
        {
            if (!CheckAttribute(_entity.UserAccountName,30))
            {
                _error = 1;
                return false;
            }

            if (!CheckAttribute(_entity.UserAccountPassword,50))
            {
                _error = 2;
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Check/*' />
        public string Check()
        {
            if (!CheckRecord())
            {
                switch (_error)
                {
                    case (int)LogInErrorsEnum.UserNameError: return "من فضلك تأكد من إدخال اسم المستخدم بشكل صحيح.";
                    case (int)LogInErrorsEnum.UserPasswordError: return "من فضلك تأكد من إدخال كلمة المرور بشكل صحيح و ذلك بمراعاة:\r\n\t\r\n\t- أن تكون بحد أدنى 8 حروف أو أرقام.\r\n\t- أن تحتوي حروف إنجليزية صغيرة أو كبيرة أو الحروف الخاصة (@ - $ - % - ^ - & - * - _  - '-').\r\n\t- أن تحتوي أرقام.";
                    //default: return "Existing User Name or User Password";
                }
            }

            return "";
        }
    }
}
