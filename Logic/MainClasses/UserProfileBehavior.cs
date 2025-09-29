using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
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
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/UserProfileBehavior/*' />
    public class UserProfileBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<UserProfileEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            UserProfileEntity? entity;
            var profile = Entity as UserProfileEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userProfiles.FirstOrDefault(u => (u.UserRealName == profile.UserRealName)
                                                               || (u.UserEmail    == profile.UserEmail)
                                                               || (u.UserPhone    == profile.UserPhone));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userProfiles.Add(Entity as UserProfileEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.UserProfile ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.UserProfile OFF");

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
                context.userProfiles.Remove(Entity as UserProfileEntity);
                
                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userProfiles.Update(Entity as UserProfileEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            UserProfileEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userProfiles.First(u => (u.UserRealName == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            UserProfileEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userProfiles.First(u => (u.UserId == id));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<UserProfileEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.userProfiles.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<UserProfileEntity>();
            var source = this.RetrieveAll() as IEnumerable<UserProfileEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<UserProfileEntity>();
            var source = RetrieveAll() as IEnumerable<UserProfileEntity>;   

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(u => u.UserRealName.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            using (var context = new ApplicationDbContext())
            {
                var id = context.userProfiles.OrderBy(u=>u.UserId).Last().UserId;
                return id;
            }
        }
    }
}
