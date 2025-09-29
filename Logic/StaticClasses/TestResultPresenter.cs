using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using MBTI_Search_Engine.Logic.TransferClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/TestResultPresenter/*" />
    public static class TestResultPresenter
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetreiveTypeInformation/*" />
        public static TypeDataTransfer RetreiveTypeInformation(String personalityType)
        {
            var typesInformation = Transfer.RetrieveAll(new TypeTransfer()) as IEnumerable<TypeDataTransfer>;

            var requiredTypeInformation = typesInformation.First(t => t.TypeCode == personalityType);

            return requiredTypeInformation;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetrieveRatios/*" />
        public static decimal[] RetrieveRatios(int id)
        {
            var ratios = new decimal[8];

            var entity = DatabaseConnector.GetEntity(new UserRatioBehavior(),id) as UserRatioEntity;

            ratios[0] = entity.ERatio;
            ratios[1] = entity.IRatio;
            ratios[2] = entity.SRatio;
            ratios[3] = entity.NRatio;

            ratios[4] = entity.FRatio;
            ratios[5] = entity.TRatio;
            ratios[6] = entity.PRatio;
            ratios[7] = entity.JRatio;

            return ratios;
        }
    }
}
