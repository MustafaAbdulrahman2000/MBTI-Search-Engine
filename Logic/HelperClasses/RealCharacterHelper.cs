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
    /// <include file="Documentation/HelperClassesDocumentation.xml" path='docs/members[@name="helper-classes"]/RealCharacterHelper/*' />
    public class RealCharacterHelper : IValidater
    {
        private CharacterRealEntity _entity;
        private int _error;

        public RealCharacterHelper(CharacterRealEntity entity)
        {
            _entity = entity;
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
            if (!CheckAttribute(_entity.CharacterName,200))
            {
                _error = 1;
                return false;
            }

            if (!CheckAttribute(_entity.CharacterGender,6))
            {
                _error = 2;
                return false;
            }

            if (!CheckAttribute(_entity.CharacterBirthPlace,200))
            {
                _error = 3;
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
                    case (int)RealCharacterErrorsEnum.CharacterNameError: return "Invalid Character Name";
                    case (int)RealCharacterErrorsEnum.CharacterGenderError: return "Invalid Character Gender";
                    case (int)RealCharacterErrorsEnum.CharacterBirthPlaceError: return "Invalid Character Birth Place";
                }
            }

            return "Character Added Successfully";
        }
    }
}
