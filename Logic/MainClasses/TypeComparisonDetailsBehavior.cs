using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.MainClasses
{
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/TypeComparisonDetailsBehavior/*' />
    public class TypeComparisonDetailsBehavior : IDatabaseConnector, ISpecificRetrieval
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<TypeComparisonDetailsEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            TypeComparisonDetailsEntity? entity;
            var comparisonDetails = Entity as TypeComparisonDetailsEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeComparisonDetails.FirstOrDefault(t => (t.ComparisonTypeOpinion == comparisonDetails.ComparisonTypeOpinion));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.typeComparisonDetails.Add(Entity as TypeComparisonDetailsEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.ComparisonDetails ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.ComparisonDetails OFF");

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
                context.typeComparisonDetails.Remove(Entity as TypeComparisonDetailsEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.typeComparisonDetails.Update(Entity as TypeComparisonDetailsEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            TypeComparisonDetailsEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeComparisonDetails.First(t => (t.ComparisonTypeOpinion == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Retrieve/*' />
        public IDatabaseEntity Retrieve(int id1, int id2)
        {
            TypeComparisonDetailsEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeComparisonDetails.First(t => (t.ComparisonId == id1)&&(t.TypeId == id2));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<TypeComparisonDetailsEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.typeComparisonDetails.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<TypeComparisonDetailsEntity>();
            var source = this.RetrieveAll() as IEnumerable<TypeComparisonDetailsEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<TypeComparisonDetailsEntity>();
            var source = RetrieveAll() as IEnumerable<TypeComparisonDetailsEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(t => t.ComparisonTypeOpinion.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            TypeComparisonDetailsEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeComparisonDetails.First(t => (t.ComparisonId == id));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.typeComparisonDetails.OrderBy(tcd => tcd.ComparisonId).Last().ComparisonId;
            }

            return id;
        }
    }
}
