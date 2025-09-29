using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/ComparisonHandler/*" />
    public static class ComparisonHandler
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetTypeId/*" />
        public static int GetTypeId(string type)
        {   
            var entity = DatabaseConnector.GetEntity(new TypeBehavior(),type) as TypeEntity;

            var id = entity.TypeId;

            return id;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetTypeOpinion/*" />
        public static string GetTypeOpinion(int comparison, string type)
        {
            var id = GetTypeId(type);

            ISpecificRetrieval retrieval = new TypeComparisonDetailsBehavior();

            var entity = retrieval.Retrieve(comparison,id) as TypeComparisonDetailsEntity;

            return entity.ComparisonTypeOpinion;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetComparisonTitle/*" />
        public static string GetComparisonTitle(int comparison)
        {
            var entity = DatabaseConnector.GetEntity(new ComparisonBehavior(),comparison) as TypeComparisonEntity;

            return entity.ComparisonTitle;
        }

    }
}
