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
    /// <include file="Documentation/MainClassesDocumentation.xml" path='docs/members[@name="main-classes"]/FictionalCharacterBehavior/*' />
    public class FictionalCharacterBehavior : IDatabaseConnector
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Entity/*' />
        public IDatabaseEntity Entity { get; set; }
        public Func<CharacterFictionalEntity, bool> Predicate { get; set; }

        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/CheckExistence/*' />
        public bool CheckExistence()
        {
            CharacterFictionalEntity? entity;
            var fictional = Entity as CharacterFictionalEntity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.fictionalCharacters.FirstOrDefault(f => (f.CharacterName == fictional.CharacterName));
            }

            return entity is not null;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Add/*' />
        public void Add()
        {
            using (var context = new ApplicationDbContext())
            {
                context.fictionalCharacters.Add(Entity as CharacterFictionalEntity);

                context.Database.OpenConnection();
                try
                {
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.FictionalCharacter ON");
                    context.SaveChanges();
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT MBTI.FictionalCharacter OFF");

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
                context.fictionalCharacters.Remove(Entity as CharacterFictionalEntity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Update/*' />
        public void Update()
        {
            var entity = Entity as CharacterFictionalEntity;
           
            using (var context = new ApplicationDbContext())
            {
                context.fictionalCharacters.Update(entity);

                context.SaveChanges();
            }
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveString/*' />
        public IDatabaseEntity Retrieve(String key)
        {
            CharacterFictionalEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.fictionalCharacters.First(f => (f.CharacterName == key));
            }

            return entity;
        }
        public int RetrieveId(String key)
        {
            CharacterFictionalEntity entity;

            using (var context = new ApplicationDbContext())
            {
                entity = context.fictionalCharacters.First(f => (f.CharacterName == key));
            }

            return entity.CharacterId;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAll/*' />
        public IEnumerable<IDatabaseEntity> RetrieveAll()
        {
            var result = new List<CharacterFictionalEntity>();

            using (var context = new ApplicationDbContext())
            {
                result = context.fictionalCharacters.ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Filter/*' />
        public IEnumerable<IDatabaseEntity> Filter()
        {
            var result = new List<CharacterFictionalEntity>();
            var source = this.RetrieveAll() as IEnumerable<CharacterFictionalEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(Predicate).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Search/*' />
        public IEnumerable<IDatabaseEntity> Search(string key)
        {
            var result = new List<CharacterFictionalEntity>();
            var source = RetrieveAll() as IEnumerable<CharacterFictionalEntity>;

            using (var context = new ApplicationDbContext())
            {
                result = source.Where(f => f.CharacterName.Contains(key)).ToList();
            }

            return result;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveLastId/*' />
        public int RetrieveLastId()
        {
            int id;

            using (var context = new ApplicationDbContext())
            {
                id = context.fictionalCharacters.OrderBy(f => f.CharacterId).Last().CharacterId;
            }

            return id;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveInt/*' />
        public IDatabaseEntity Retrieve(int id)
        {
            var entity = new CharacterFictionalEntity();

            using (var context = new ApplicationDbContext())
            {
                entity = context.fictionalCharacters.First(f => f.CharacterId == id); 
            }
            return entity;
        }
    }
}
