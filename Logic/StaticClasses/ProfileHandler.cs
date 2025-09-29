using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.HelperClasses;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/ProfileHandler/*" />
    public static class ProfileHandler
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/CheckProfileInfo_001/*" />
        public static (bool, string) CheckProfileInfo_001(UserProfileEntity entity)
        {
            IProfileValidater validater = new UserProfileHelper(entity);

            var operation = validater.CheckProfileFields_001();
            var message   = validater.ShowProfileMessage_001();
            
            return (operation, message);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/CheckProfileInfo_002/*" />
        public static (bool, string) CheckProfileInfo_002(UserProfileEntity entity, UserAccountEntity entity1)
        {
            IProfileValidater validater1   = new UserProfileHelper(entity);
            IValidater        validater2   = new UserAccountHelper(entity1);
            ISpecificValidater2 validater3 = new UserAccountHelper(entity1);

            ILoginChecker checker = new UserAccountBehavior();

            var operation1 = validater1.CheckProfileFields_002();
            var operation2 = validater2.CheckRecord();
            var operation3 = validater3.CheckPassword(entity1.UserAccountPassword);
            var operation4 = !checker.CheckUserInformationUpdated(entity1.UserAccountName, entity1.UserAccountPassword);

            var finalMessage = (operation1 == false) ? validater1.ShowProfileMessage_002() :
                               (operation2 == false) ? validater2.Check() :
                               (operation3 == false) ? "من فضلك تأكد من إدخال كلمة المرور بشكل صحيح و ذلك بمراعاة:\r\n\t\r\n\t- أن تكون بحد أدنى 8 حروف أو أرقام.\r\n\t- أن تحتوي حروف إنجليزية صغيرة أو كبيرة أو الحروف الخاصة (@ - $ - % - ^ - & - * - _  - '-').\r\n\t- أن تحتوي أرقام.":
                               (operation4 == false) ? "اسم المستخدم أو كلمة المرور موجودة بالفعل من فضلك تأكد من إدخال معلومات دخول صحيحة." :
                               "";

            return (operation1 && operation2 && operation3 && operation4, finalMessage);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/CheckProfileInfo_003/*" />
        public static (bool, string) CheckProfileInfo_003(UserProfileEntity entity)
        {
            IProfileValidater validater = new UserProfileHelper(entity);

            var operation = validater.CheckProfileFields_003();
            var message   = validater.ShowProfileMessage_003();

            return (operation, message);
        }
    }
}
