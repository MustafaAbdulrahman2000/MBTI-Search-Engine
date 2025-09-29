using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/TestAnalyzer/*" />
    public static class TestAnalyzer
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/CombineTestWithAnswers/*" />
        public static IEnumerable<QuestionDataTransfer> CombineTestWithAnswers(IEnumerable<QuestionEntity> questions, IEnumerable<String> answers)
        {
            var questionsWithAnswers = new List<QuestionDataTransfer>();

            for (int i = 0; i < questions.Count(); ++i)
            {
                var record = new QuestionDataTransfer
                {
                    QuestionId = questions.ElementAt(i).QuestionId,
                    QuestionTitle = questions.ElementAt(i).QuestionTitle,
                    QuestionFirstAnswer = questions.ElementAt(i).QuestionFirstAnswer,
                    QuestionSecondAnswer = questions.ElementAt(i).QuestionSecondAnswer,
                    UserAnswer = answers.ElementAt(i)
                };

                questionsWithAnswers.Add(record);
            }

            questionsWithAnswers = questionsWithAnswers.OrderBy(q => q.QuestionId).ToList();

            return questionsWithAnswers;
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/RetreiveQuestionBatch/*" />
        public static IEnumerable<QuestionDataTransfer> RetreiveQuestionBatch(IEnumerable<QuestionDataTransfer> answers, int personalityComponent)
        {
            var requiredAnswers = new List<QuestionDataTransfer>();

            var takeRange = answers.Count() / 4;
            var skipRange = (personalityComponent - 1) * takeRange;

            requiredAnswers = answers.Skip(skipRange).Take(takeRange).ToList();

            return requiredAnswers;
        }
        private static decimal CalculateComponentRatio(IEnumerable<QuestionDataTransfer> answers, int batchSize, int option)
        {
            var count = 0;
            var ratio = 0m;

            var model = (option == 1) ? answers.Select(s => s.QuestionFirstAnswer).ToList() : answers.Select(s => s.QuestionSecondAnswer).ToList();
            var userAnswers = answers.Select(s => s.UserAnswer).ToList();

            for (int i = 0; i < model.Count(); ++i)
                if (model.ElementAt(i) == userAnswers.ElementAt(i))
                    count++;


            ratio = (Convert.ToDecimal(count) / Convert.ToDecimal(batchSize)) * 100m;

            return ratio;
        }
        private static char CheckPersonalityComponent(IEnumerable<QuestionDataTransfer> answers, int personalityComponent)
        {
            var requiredAnswers = RetreiveQuestionBatch(answers, personalityComponent);

            var batchSize = answers.Count() / 4;

            var ratio1 = CalculateComponentRatio(requiredAnswers, batchSize, 1);
            var ratio2 = CalculateComponentRatio(requiredAnswers, batchSize, 2);

            var predicate = ratio1 > ratio2;
            var component = ' ';

            switch (personalityComponent)
            {
                case 1: component = (predicate) ? 'E' : 'I'; break;
                case 2: component = (predicate) ? 'S' : 'N'; break;
                case 3: component = (predicate) ? 'F' : 'T'; break;
                case 4: component = (predicate) ? 'P' : 'J'; break;
                default: break;
            }

            return (component);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/AnalyzePersonalityType/*" />
        public static String AnalyzePersonalityType(IEnumerable<QuestionDataTransfer> answers)
        {
            var E_I_Component  = CheckPersonalityComponent(answers, (int)PersonalityTypeComponentsEnum.ExtraversionIntroversionComponent);
            var S_N_Component = CheckPersonalityComponent(answers, (int)PersonalityTypeComponentsEnum.SensingINtuitionComponent);
            var F_T_Component = CheckPersonalityComponent(answers, (int)PersonalityTypeComponentsEnum.FeelingThinkingComponent);
            var P_T_Component = CheckPersonalityComponent(answers, (int)PersonalityTypeComponentsEnum.PerceivingJudgingComponent);

           

            return (E_I_Component + "" + S_N_Component + "" + F_T_Component + "" + P_T_Component);
        }
        private static decimal[] CalculateComponentRatios(IEnumerable<QuestionDataTransfer> answers, int personalityComponent)
        {
            var requiredAnswers = RetreiveQuestionBatch(answers, personalityComponent);

            var batchSize = answers.Count() / 4;

           
            var ratio1 = CalculateComponentRatio(requiredAnswers, batchSize, 1);
            var ratio2 = CalculateComponentRatio(requiredAnswers, batchSize, 2);


            return new decimal[] { ratio1, ratio2};
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/AnalyzePersonalityRatios/*" />
        public static decimal[] AnalyzePersonalityRatios(IEnumerable<QuestionDataTransfer> answers)
        {
            var E_I_Component = CalculateComponentRatios(answers, (int)PersonalityTypeComponentsEnum.ExtraversionIntroversionComponent);
            var S_N_Component = CalculateComponentRatios(answers, (int)PersonalityTypeComponentsEnum.SensingINtuitionComponent);
            var F_T_Component = CalculateComponentRatios(answers, (int)PersonalityTypeComponentsEnum.FeelingThinkingComponent);
            var P_T_Component = CalculateComponentRatios(answers, (int)PersonalityTypeComponentsEnum.PerceivingJudgingComponent);

            var ratios = new decimal[]
            {
                E_I_Component[0],
                E_I_Component[1],

               S_N_Component[0],
               S_N_Component[1],

               F_T_Component[0],
               F_T_Component[1],

               P_T_Component[0],
               P_T_Component[1]
            };

            return ratios;

        }
    }
}
