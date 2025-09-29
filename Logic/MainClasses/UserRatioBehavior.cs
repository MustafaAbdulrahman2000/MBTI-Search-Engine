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
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/UserRatioBehavior/*' />
    public class UserRatioBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity{ get; set; }
        public Func<UserRatioEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userRatios.Add(Entity as UserRatioEntity);

                context.Database.OpenConnection();
                try
                {
                   // context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.Ratio ON");
                    context.SaveChanges();
                   //context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.Ratio OFF");

                }
                finally
                {
                    context.Database.CloseConnection();
                }
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            throw new NotImplementedException();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Delete/*' />
        public void Delete()
        {
                using (var context = new ApplicationDbContext())
                {
                    context.userRatios.Remove(Entity as UserRatioEntity);

                    context.SaveChanges();
                }
            }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            throw new NotImplementedException();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(string key)
        {
            throw new NotImplementedException();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            UserRatioEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userRatios.First(u => (u.RatioId == id));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<UserRatioEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.userRatios.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.userRatios.OrderBy(r => r.RatioId).Last().RatioId;
            }

            return id;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            throw new NotImplementedException();
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userRatios.Update(Entity as UserRatioEntity);

                context.SaveChanges();
            }
        }
    }
}
