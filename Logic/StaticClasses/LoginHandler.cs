using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.HelperClasses;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using MBTI_Search_Engine.Logic.TransferClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/LoginHandler/*" />
    public static class LoginHandler
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/LogInValidation/*" />
        public static (bool,String) LogInValidation(String userName, String userPassword)
        {
            IValidater validater = new UserAccountHelper(new UserAccountEntity
            {
                UserAccountName = userName,
                UserAccountPassword = userPassword
            });

            return ((validater.Check() == ""), validater.Check()); 
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/CheckExistenceUserNameAndPassword/*" />
        public static bool CheckExistenceUserNameAndPassword(String userName, String userPassword)
        {
            ILoginChecker checker = new UserAccountBehavior();

            return (checker.CheckUserNameExistence(userName) && checker.CheckUserPasswordExistence(userPassword));
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/LogIn_000/*" />
        public static bool LogIn_000(string userName, string userPassword)
        {
            var operation1 = LogInValidation(userName, userPassword);
            var operation2 = CheckExistenceUserNameAndPassword(userName, userPassword);
            var operation3 = (operation1.Item1 == true && operation2 == true);

            if (operation3)
            {
                var account = DatabaseConnector.GetEntity(new UserAccountBehavior(), userName) as UserAccountEntity;
                int id = account.UserAccountId;

                return id > 11;
            }

            return false;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/LogIn_001/*" />
        public static (bool,string) LogIn_001(string userName, string userPassword)
        {
            var operation1 = LogInValidation(userName, userPassword);
            var operation2 = CheckExistenceUserNameAndPassword(userName, userPassword);

            var message    = (operation1.Item1 == false) ? operation1.Item2:
                             (operation2       == false) ? "اسم المستخدم أو كلمة المرور غير موجودة من فضلك تأكد من إدخال معلومات دخول صحيحة.\r\n" :
                             "تم تسجيل الدخول بشكل صحيح.";

            return ((operation1.Item1 == true) && (operation2 == true),message);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/LogIn_002/*" />
        public static (bool,string) LogIn_002(string userName, string userPassword)
        {
            ISpecificValidater2 validater = new UserAccountHelper(new UserAccountEntity()
            {
                UserAccountName     = userName,
                UserAccountPassword = userPassword
            });

            var operation1 = validater.CheckPassword(userPassword);
            var operation2 = LogIn_001(userName, userPassword);

            var message = (operation1 == false)       ? "من فضلك تأكد من إدخال كلمة المرور بشكل صحيح و ذلك بمراعاة:\r\n\t\r\n\t- أن تكون بحد أدنى 8 حروف أو أرقام.\r\n\t- أن تحتوي حروف إنجليزية صغيرة أو كبيرة أو الحروف الخاصة (@ - $ - % - ^ - & - * - _  - '-').\r\n\t- أن تحتوي أرقام." :
                          (operation2.Item1 == false) ? operation2.Item2:
                          "تم تسجيل الدخول بشكل صحيح.";

            return ((operation1 == true) && (operation2.Item1 == true), message);
        }
    }
}
