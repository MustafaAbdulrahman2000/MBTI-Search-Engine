using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.HelperClasses
{
    /// <include file="Documentation/HelperClassesDocumentation.xml" path='docs/members[@name="helper-classes"]/ComparisonHelper/*' />
    public class ComparisonHelper : IValidater
    {
        private TypeComparisonEntity _entity;

        public ComparisonHelper(TypeComparisonEntity entity)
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
            if (!CheckAttribute(_entity.ComparisonTitle, 2000))
            {
                return false;
            }

            return true;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Check/*' />
        public string Check()
        {
            if (!CheckRecord())
                return "Comparison Title is too large";

            return "Comparison added successfully";
        }
    }
}
