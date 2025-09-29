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
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/TestBuilder/*" />
    public static class TestBuilder
    {
        private static IDatabaseConnector db = new QuestionBehavior();

        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/BuildTest/*" />
        public static IEnumerable<QuestionEntity> BuildTest()
        {
            var questions = db.RetrieveAll() as IEnumerable<QuestionEntity>;
            var random = new Random();

            var minimumValue = 1;
            var maximumValue = questions.Count();

            var testQuestions = questions.OrderBy(q => random.Next(minimumValue, maximumValue)).ToList();

            return testQuestions;
        }
    }
}
