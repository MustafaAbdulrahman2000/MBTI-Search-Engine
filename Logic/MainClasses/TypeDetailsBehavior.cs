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
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/TypeDetailsBehavior/*' />
    public class TypeDetailsBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<TypeDetailsEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            TypeDetailsEntity? entity;
            var typeDetails = Entity as TypeDetailsEntity;

            using (var context = new ApplicationDbContext())
            { 
                entity = context.typeDetails.FirstOrDefault(t => (t.TypeDetailsId == typeDetails.TypeDetailsId));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.typeDetails.Add(Entity as TypeDetailsEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.MBTITypeDetails ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.MBTITypeDetails OFF");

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
                context.typeDetails.Remove(Entity as TypeDetailsEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.typeDetails.Update(Entity as TypeDetailsEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            TypeDetailsEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeDetails.First(t => (t.TypeDescription == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            TypeDetailsEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.typeDetails.First(t => (t.TypeDetailsId == id));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<TypeDetailsEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.typeDetails.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<TypeDetailsEntity>();
            var source = this.RetrieveAll() as IEnumerable<TypeDetailsEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<TypeDetailsEntity>();
            var source = RetrieveAll() as IEnumerable<TypeDetailsEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(t => t.TypeDescription.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.typeDetails.OrderBy(td => td.TypeDetailsId).Last().TypeDetailsId;
            }

            return id;
        }
    }
}
