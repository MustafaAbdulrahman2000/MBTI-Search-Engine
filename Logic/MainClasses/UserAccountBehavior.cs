using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Logic.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MBTI_Search_Engine.Logic.MainClasses
{
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/UserAccountBehavior/*' />
    public class UserAccountBehavior : IDatabaseConnector,ILoginChecker
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<UserAccountEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            UserAccountEntity? entity;
            var account = Entity as UserAccountEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.FirstOrDefault(u => (u.UserAccountName     == account.UserAccountName)
                                                              ||  (u.UserAccountPassword == account.UserAccountPassword));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence2()
        {
            UserAccountEntity? entity;
            var account = Entity as UserAccountEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.FirstOrDefault(u => (u.UserAccountName     == account.UserAccountName)
                                                               && (u.UserAccountPassword == account.UserAccountPassword));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserNameExistence/*' />
        public bool CheckUserNameExistence(string userName)
        {
            UserAccountEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.FirstOrDefault(u => (u.UserAccountName == userName));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserPasswordExistence/*' />
        public bool CheckUserPasswordExistence(string userPassword)
        {
            UserAccountEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.FirstOrDefault(u => (u.UserAccountPassword == userPassword));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userAccounts.Add(Entity as UserAccountEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.UserAccount ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.UserAccount OFF");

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
                context.userAccounts.Remove(Entity as UserAccountEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            using (var context = new ApplicationDbContext())
            {
                context.userAccounts.Update(Entity as UserAccountEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            UserAccountEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.First(u => (u.UserAccountName == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<UserAccountEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.userAccounts.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<UserAccountEntity>();
            var source = this.RetrieveAll() as IEnumerable<UserAccountEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<UserAccountEntity>();
            var source = RetrieveAll() as IEnumerable<UserAccountEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(u => u.UserAccountName.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            UserAccountEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.userAccounts.First(u => (u.UserAccountId == id));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.userAccounts.OrderBy(u => u.UserAccountId).Last().UserAccountId;
            }

            return id;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckUserInformationUpdated/*' />
        public bool CheckUserInformationUpdated(string userName, string userPassword)
        {
            int id = (Retrieve(userName) as UserAccountEntity).UserAccountId;

            bool result = false;

            using(var context = new ApplicationDbContext())
            {
                result = context.userAccounts.FirstOrDefault(a => (a.UserAccountId != id) && ((a.UserAccountName == userName) || (a.UserAccountPassword == userPassword))) is not null;
            }

            return result;
        }
    }
}
