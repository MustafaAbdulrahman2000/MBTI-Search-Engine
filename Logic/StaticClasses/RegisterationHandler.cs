using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.HelperClasses;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RegisterationHandler/*" />
    public static class RegisterationHandler
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/ValidateRegisterationPage_001/*" />
        public static (bool, string) ValidateRegisterationPage_001(string name, string address, string gender)
        {
            UserProfileHelper validater = new UserProfileHelper(new UserProfileEntity
            {
                UserRealName = name,
                UserAddress = address,
                UserGender = gender
            });

            var result = validater.CheckRegisterationFields_001();
            var message = validater.ShowRegisterationMessage_001();

            return (result, message);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/ValidateRegisterationPage_002/*" />
        public static (bool, string) ValidateRegisterationPage_002(string phone, string email, string userName, string userPassword)
        {
            IProfileValidater validater1   = new UserProfileHelper(new UserProfileEntity
            {
                UserPhone = phone,
                UserEmail = email,
            });
            IValidater        validater2   = new UserAccountHelper(new UserAccountEntity
            {
                UserAccountName = userName,
                UserAccountPassword = userPassword
            });
            ISpecificValidater2 validater3 = new UserAccountHelper(new UserAccountEntity
            {
                UserAccountName     = userName,
                UserAccountPassword = userPassword
            });
            ILoginChecker     checker      = new UserAccountBehavior();

            var firstOperation  = validater1.CheckRegisterationFields_002();
            var secondOperation = validater3.CheckPassword(userPassword);
            var thirdOperation  = (!checker.CheckUserNameExistence(userName) && !checker.CheckUserPasswordExistence(userPassword));



            var firstMessage   = validater1.ShowRegisterationMessage_002();
            var secondMessage  = "من فضلك تأكد من إدخال كلمة المرور بشكل صحيح و ذلك بمراعاة:\r\n\t\r\n\t- أن تكون بحد أدنى 8 حروف أو أرقام.\r\n\t- أن تحتوي حروف إنجليزية صغيرة أو كبيرة أو الحروف الخاصة (@ - $ - % - ^ - & - * - _  - '-').\r\n\t- أن تحتوي أرقام.";
            var thirdMessage   = validater2.Check();

            var errorMessage = (firstMessage == "") ? thirdMessage : firstMessage;
            var finalMessage = (errorMessage == "") ? 
                               (secondOperation == false)? "من فضلك تأكد من إدخال كلمة المرور بشكل صحيح و ذلك بمراعاة:\r\n\t\r\n\t- أن تكون بحد أدنى 8 حروف أو أرقام.\r\n\t- أن تحتوي حروف إنجليزية صغيرة أو كبيرة أو الحروف الخاصة (@ - $ - % - ^ - & - * - _  - '-').\r\n\t- أن تحتوي أرقام.":
                               (thirdOperation == true)? "": "اسم المستخدم أو كلمة المرور موجودة بالفعل من فضلك تأكد من إدخال معلومات دخول صحيحة.\r\n" :
                               errorMessage;

            return ((firstOperation && secondOperation && thirdOperation && thirdMessage == ""), finalMessage);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/ValidateRegisterationPage_003/*" />
        public static (bool, string) ValidateRegisterationPage_003(string education, string job, string maritalStatus)
        {
            IProfileValidater validater = new UserProfileHelper(new UserProfileEntity
            {
                UserEducation = education,
                UserJobTitle = job,
                UserMaritalStatus = maritalStatus
            });

            var operation = validater.CheckRegisterationFields_003();
            var message   = validater.ShowRegisterationMessage_003();

            return (operation,message);
        }

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Register1/*" />
        public static UserProfileEntity Register1(UserProfileEntity entity,string name, DateTime date,string address, string gender)
        {
            entity.UserRealName = name;
            entity.UserBirthDate = date;
            entity.UserAddress = address;
            entity.UserGender = gender;

            return entity;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Register2A/*" />
        public static UserProfileEntity Register2(UserProfileEntity entity, string phone, string email)
        {
            entity.UserPhone = phone;
            entity.UserEmail = email;

            return entity;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Register2B/*" />
        public static UserAccountEntity Register2(UserAccountEntity entity, string name, string password)
        {
            entity.UserAccountName = name;
            entity.UserAccountPassword = password;

            return entity;
        }

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Register3/*" />
        public static (UserProfileEntity,UserAccountEntity) Register3(UserProfileEntity entity,UserAccountEntity entity1, string education, string job, string maritalStatus)
        {
            entity.UserEducation     = education;
            entity.UserJobTitle      = job;
            entity.UserMaritalStatus = maritalStatus;

            var id = DatabaseConnector.GetLastId(new UserProfileBehavior())+ 1;

            entity.UserId = id;
            entity.TypeId = 1;
            entity.TestId = 1;

            entity1.UserAccountId = entity.UserId;

            return (entity,entity1);
        }

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/Register/*" />
        public static  void Register(UserProfileEntity profile, UserAccountEntity account)
        {
            DatabaseConnector.AddEntity(new UserProfileBehavior()
            {
                Entity = profile
            });
            DatabaseConnector.AddEntity(new UserAccountBehavior()
            {
                Entity = account
            });
        }

    }
}
