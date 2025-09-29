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
    /// <include file="Documentation/HelperClassesDocumentation.xml" path='docs/members[@name="helper-classes"]/UserProfileHelper/*' />
    public class UserProfileHelper : IValidater, IProfileValidater,ISpecificValidater1
    {
        private UserProfileEntity _entity;
        private int _error = 0;

        public UserProfileHelper(UserProfileEntity entity)
        {
            _entity = entity;
        }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckEmail/*' />
        public bool CheckEmail(String email)
        {
            // content validation
            if (!(email.Contains('@')) || !(email.Contains(".com")))
                return false;

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckPhone/*' />
        public bool CheckPhone(String phone)
        {
            // content validation
            if (phone[..3] != "010" && phone[..3] != "011" && phone[..3] != "012" && phone[..3] != "015"|| phone.Length != 11)
                return false;

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckAddress/*' />
        public bool CheckAddress(String address)
        {
            var addressComponents = address.Split("-");

            var component1 = addressComponents[0];
            var component2 = addressComponents[1];
            var component3 = addressComponents[2];

            return (component1 != "" && component2 != "" && component3 != "");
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
            if (!CheckAttribute(_entity.UserRealName,50))
            {
                _error = 1;
                return false;
            }

            if (!CheckAttribute(_entity.UserPhone,11) || !CheckPhone(_entity.UserPhone))
            {
                _error = 2;
                return false;
            }

            if (!CheckAttribute(_entity.UserEmail,200) || !CheckEmail(_entity.UserEmail))
            {
                _error = 3;
                return false;
            }

            if (!CheckAttribute(_entity.UserAddress,200) || !CheckAddress(_entity.UserAddress))
            {
                _error = 4;
                return false;
            }

            if (!CheckAttribute(_entity.UserGender,6))
            {
                _error = 5;
                return false;
            }

            if (!CheckAttribute(_entity.UserEducation,200))
            {
                _error = 6;
                return false;
            }

            if (!CheckAttribute(_entity.UserJobTitle, 200))
            {
                _error = 7;
                return false;
            }

            if (!CheckAttribute(_entity.UserMaritalStatus,20))
            {
                _error = 8;
                return false;
            }

            return true;

        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_001/*' />
        public bool CheckRegisterationFields_001()
        {
            if (!CheckAttribute(_entity.UserRealName, 50))
            {
                _error = 1;
                return false;
            }

            if (!CheckAttribute(_entity.UserAddress, 200) || !CheckAddress(_entity.UserAddress))
            {
                _error = 4;
                return false;
            }

            if (!CheckAttribute(_entity.UserGender, 6))
            {
                _error = 5;
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_002/*' />
        public bool CheckRegisterationFields_002()
        {
            if (!CheckAttribute(_entity.UserPhone, 11) || !CheckPhone(_entity.UserPhone))
            {
                _error = 2;
                return false;
            }

            if (!CheckAttribute(_entity.UserEmail, 200) || !CheckEmail(_entity.UserEmail))
            {
                _error = 3;
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckRegisterationFields_003/*' />
        public bool CheckRegisterationFields_003()
        {
            if (!CheckAttribute(_entity.UserEducation, 200))
            {
                _error = 6;
                return false;
            }

            if (!CheckAttribute(_entity.UserJobTitle, 200))
            {
                _error = 7;
                return false;
            }

            if (!CheckAttribute(_entity.UserMaritalStatus, 20))
            {
                _error = 8;
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_001/*' />
        public bool CheckProfileFields_001()
        {
            if (!CheckAttribute(_entity.UserRealName, 50))
            {
                _error = 1;
                return false;
            }

            if (!CheckAttribute(_entity.UserGender, 6))
            {
                _error = 5;
                return false;
            }

            if (!CheckAttribute(_entity.UserMaritalStatus, 20))
            {
                _error = 8;
                return false;
            }

            if (!CheckAttribute(_entity.UserAddress, 200) || !CheckAddress(_entity.UserAddress))
            {
                _error = 4;
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_002/*' />
        public bool CheckProfileFields_002()
        {
            return CheckRegisterationFields_002();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckProfileFields_003/*' />
        public bool CheckProfileFields_003()
        {
            if (!CheckAttribute(_entity.UserEducation, 200))
            {
                _error = 6;
                return false;
            }

            if (!CheckAttribute(_entity.UserJobTitle, 200))
            {
                _error = 7;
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
                    case (int)RegisterationErrorsEnum.UserNameError: return "Invalid User Real Name";
                    case (int)RegisterationErrorsEnum.UserPhoneError: return "Invalid User Phone";
                    case (int)RegisterationErrorsEnum.UserEmailError: return "Invalid User Email";
                    case (int)RegisterationErrorsEnum.UserAddressError: return "Invalid User Address";
                    case (int)RegisterationErrorsEnum.UserGenderError: return "Invalid User Gender";
                    case (int)RegisterationErrorsEnum.UserEducationError: return "Invalid User Education";
                    case (int)RegisterationErrorsEnum.UserJobTitleError: return "Invalid User Job Title";
                    case (int)RegisterationErrorsEnum.UserMaritalStatusError: return "Invalid User Marital Status";
                }
            }

            return "User Profile Created Successfully";
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_001/*' />
        public string ShowRegisterationMessage_001()
        {
            if (!CheckRegisterationFields_001())
            {
                switch (_error)
                {
                    case (int)RegisterationErrorsEnum.UserNameError: return "من فضلك تأكد من إدخال الاسم الكامل بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserAddressError: return "من فضلك تأكد من إدخال العنوان الشخصي بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserGenderError: return "من فضلك تأكد من إدخال الجنس بشكل صحيح.";
                    default: return "";
                }
            }
            else
            {
                return "";
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_002/*' />
        public string ShowRegisterationMessage_002()
        {
            if (!CheckRegisterationFields_002())
            {
                switch (_error)
                {   
                    case (int)RegisterationErrorsEnum.UserPhoneError: return "من فضلك تأكد من إدخال رقم التيليفون الخاص بك بشكل صحيح و ذلك بمراعاة:\r\n\r\n\t- أن يبدأ بالكود الخاص بشركة الاتصالات التابع لها (010 - 011 - 012 - 015).\r\n\t- أن يكون الرقم طوله 11 رقم.";
                    case (int)RegisterationErrorsEnum.UserEmailError: return "من فضلك تأكد من إدخال عنوان البريد الإلكتروني بشكل صحيح و ذلك بمراعاة:\r\n\r\n\t- أن يحتوي على حرف (@).\r\n\t- أن ينتهي ب (.com).";    
                }
            }

            return "";
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowRegisterationMessage_003/*' />
        public string ShowRegisterationMessage_003()
        {
            if (!CheckRegisterationFields_003())
            {
                switch (_error)
                {
                    case (int)RegisterationErrorsEnum.UserEducationError: return "من فضلك تأكد من إدخال المستوى التعليمي بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserJobTitleError: return "من فضلك تأكد من إدخال المسمى الوظيفي بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserMaritalStatusError: return "من فضلك تأكد من إدخال الحالة الاجتماعية بشكل صحيح.";
                }
            }

            return "";
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_001/*' />
        public string ShowProfileMessage_001()
        {
            if (!CheckProfileFields_001())
            {
                switch (_error)
                {
                    case (int)RegisterationErrorsEnum.UserNameError: return "من فضلك تأكد من إدخال الاسم الكامل بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserGenderError: return "من فضلك تأكد من إدخال الجنس بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserMaritalStatusError: return "من فضلك تأكد من إدخال الحالة الاجتماعية بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserAddressError: return "من فضلك تأكد من إدخال العنوان الشخصي بشكل صحيح.";
                    default: return "";
                }
            }

            else
                return "";

        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_002/*' />
        public string ShowProfileMessage_002()
        {
            return ShowRegisterationMessage_002();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/ShowProfileMessage_003/*' />
        public string ShowProfileMessage_003()
        {
            if (!CheckProfileFields_003())
            {
                switch (_error)
                {
                    case (int)RegisterationErrorsEnum.UserEducationError: return "من فضلك تأكد من إدخال المستوى التعليمي بشكل صحيح.";
                    case (int)RegisterationErrorsEnum.UserJobTitleError: return "من فضلك تأكد من إدخال المسمى الوظيفي بشكل صحيح.";
                }
            }

            return "";
        }

    }
}
