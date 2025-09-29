using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.MainClasses
{
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/QuestionBehavior/*' />
    public class QuestionBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<QuestionEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            QuestionEntity? entity;
            var question = Entity as QuestionEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.questions.FirstOrDefault(q => (q.QuestionTitle == question.QuestionTitle));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.questions.Add(Entity as QuestionEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.PersonalityQuestion ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.PersonalityQuestion OFF");

                }
                finally
                {
                    context.Database.CloseConnection();
                }
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Delete/*' />
        public void Delete()
        {
            using (var context = new ApplicationDbContext())
            {
                context.questions.Remove(Entity as QuestionEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.questions.Update(Entity as QuestionEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            QuestionEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.questions.First(q => (q.QuestionTitle == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<QuestionEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.questions.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<QuestionEntity>();
            var source = this.RetrieveAll() as IEnumerable<QuestionEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<QuestionEntity>();
            var source = RetrieveAll() as IEnumerable<QuestionEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(q => q.QuestionTitle.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            var entity = new QuestionEntity();

            using (var context = new ApplicationDbContext())
            {
                entity = context.questions.First(q => q.QuestionId == id);
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.questions.OrderBy(q => q.QuestionId).Last().QuestionId;
            }

            return id;
        }

    }
}
