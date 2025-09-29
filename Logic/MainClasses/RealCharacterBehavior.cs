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
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/RealCharacterBehavior/*' />
    public class RealCharacterBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<CharacterRealEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            CharacterRealEntity? entity;
            var real = Entity as CharacterRealEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.realCharacters.FirstOrDefault(r => (r.CharacterName == real.CharacterName));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.realCharacters.Add(Entity as CharacterRealEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.RealCharacter ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.RealCharacter OFF");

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
                context.realCharacters.Remove(Entity as CharacterRealEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            var entity = Entity as CharacterRealEntity;

            using (var context = new ApplicationDbContext())
            {
                context.realCharacters.Update(entity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            CharacterRealEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.realCharacters.First(r => (r.CharacterName == key));
            }

            return entity;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<CharacterRealEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.realCharacters.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<CharacterRealEntity>();
            var source = this.RetrieveAll() as IEnumerable<CharacterRealEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<CharacterRealEntity>();
            var source = RetrieveAll() as IEnumerable<CharacterRealEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(r => r.CharacterName.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;
            using (var context = new ApplicationDbContext())
            {
                id = context.realCharacters.OrderBy(r => r.CharacterId).Last().CharacterId; 
            }

            return id;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            var entity = new CharacterRealEntity();

            using (var context = new ApplicationDbContext())
            {
                entity = context.realCharacters.First(r => r.CharacterId == id);
            }

            return entity;
        }
    }
}
