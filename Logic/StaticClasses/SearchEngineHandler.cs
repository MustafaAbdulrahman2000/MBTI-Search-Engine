using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/SearchEngineHandler/*" />
    public static class SearchEngineHandler
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetrieveFilter/*" />
        public static IEnumerable<FictionalCharacterDataTransfer> RetrieveFilter(IEnumerable<FictionalCharacterDataTransfer> entities,string text)
        {
            var filter = new List<FictionalCharacterDataTransfer>();

            switch(text)
            {
                case "اسم الشخصية":
                    filter = entities.OrderBy(f=>f.CharacterName).ToList();
                    return filter;
                case "نوع الشخصية":
                    filter = entities.OrderBy(f => f.CharacterGender).ToList();
                    return filter;
                case "اسم الأنمي":
                    filter = entities.OrderBy(f => f.CharacterAnimeName).ToList();
                    return filter;
                case "نمط الشخصية": 
                    filter = entities.OrderBy(f => f.TypeCode).ToList();
                    return filter;

                default: return entities;
            }
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/SearchFictional/*" />
        public static IEnumerable<FictionalCharacterDataTransfer> SearchFictional(IEnumerable<FictionalCharacterDataTransfer> entities,string text)
        {
            if (text == "") return entities;

            var result = new List<FictionalCharacterDataTransfer>();
            result = entities.Where(f=>f.CharacterName.Contains(text,StringComparison.CurrentCultureIgnoreCase)).ToList();
            return result;
        }

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetTypeNumber/*" />
        public static int GetType(string type)
        {
            int id;

            switch(type)
            {
                case "INTJ":
                    id = 1;
                    return id;

                case "ENTJ":
                    id = 2;
                    return id;

                case "INTP":
                    id =3;
                    return id;

                case "ENTP":
                    id = 4;
                    return id;

                case "ISTJ":
                    id = 5;
                    return id;

                case "ESTJ":
                    id = 6;
                    return id;

                case "ISTP":
                    id = 7;
                    return id;

                case "ESTP":
                    id = 8;
                    return id;

                case "INFJ":
                    id = 9;
                    return id;

                case "ENFJ":
                    id = 10;
                    return id;

                case "INFP":
                    id = 11;
                    return id;

                case "ENFP":
                    id = 12;
                    return id;

                case "ISFJ":
                    id = 13;
                    return id;

                case "ESFJ":
                    id = 14;
                    return id;

                case "ISFP":
                    id = 15;
                    return id;

                case "ESFP":
                     id = 16;
                    return id;

                default: return 0;
            }
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetTypeCode/*" />
        public static string GetType(int type)
        {
            switch (type)
            {
                case 1:
                    return "INTJ";

                case 2:
                    return "ENTJ";

                case 3:
                    return "INTP";

                case 4:
                    return "ENTP";

                case 5:
                    return "ISTJ";

                case 6:
                    return "ESTJ";

                case 7:
                    return "ISTP";

                case 8:
                    return "ESTP";

                case 9:
                    return "INFJ";

                case 10:
                    return "ENFJ";

                case 11:
                    return "INFP";

                case 12:
                    return "ENFP";

                case 13:
                    return "ISFJ";

                case 14:
                    return "ESFJ";

                case 15:
                    return "ISFP";

                case 16:
                    return "ESFP";

                default: return "";
            }
        }

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetrieveFilterReal/*" />
        public static IEnumerable<RealCharacterDataTransfer> RetrieveFilterReal(IEnumerable<RealCharacterDataTransfer> entities, string text)
        {
            var filter = new List<RealCharacterDataTransfer>();

            switch (text)
            {
               case "اسم الشخصية":
                    filter = entities.OrderBy(r => r.CharacterName).ToList();
                    return filter;
                case "نوع الشخصية":
                    filter = entities.OrderBy(r => r.CharacterGender).ToList();
                    return filter;
                case "تاريخ الميلاد":
                    filter = entities.OrderBy(r => r.CharacterBirthDate).ToList();
                    return filter;
                case "تاريخ الوفاة":
                    filter = entities.OrderBy(r => r.CharacterDieDate).ToList();
                    return filter;
                case "مكان الميلاد":
                    filter = entities.OrderBy(r => r.CharacterBirthPlace).ToList();
                    return filter;
                case "نمط الشخصية":
                    filter = entities.OrderBy(r => r.TypeCode).ToList();
                    return filter;

                default: return entities;
            }
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetrieveCategoryFilterReal/*" />
        public static IEnumerable<RealCharacterDataTransfer> RetrieveCategoryFilterReal(IEnumerable<RealCharacterDataTransfer> entities, string text)
        {
            if (text == "") return entities;
            var result = entities.Where(r => r.CharacterCategory == text).ToList();
            return result;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/SearchReal/*" />
        public static IEnumerable<RealCharacterDataTransfer> SearchReal(IEnumerable<RealCharacterDataTransfer> entities, string text)
        {
            if (text == "") return entities;

            var result = new List<RealCharacterDataTransfer>();
            result = entities.Where(r => r.CharacterName.Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToList();
            return result;
        }
        
    }
}
