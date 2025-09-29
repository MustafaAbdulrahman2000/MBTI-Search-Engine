using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.StaticClasses
{
    /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/DatabaseConnector/*" />
    public static class DatabaseConnector
    {
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetEntity1/*" />
        public static IDatabaseEntity GetEntity(IDatabaseConnector db, string text)
        {
            IDatabaseConnector connector = db;

            return db.Retrieve(text);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetEntity2/*" />
        public static IDatabaseEntity GetEntity(IDatabaseConnector db, int id)
        {
            IDatabaseConnector connector = db;

            return connector.Retrieve(id);
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/UpdateEntity/*" />
        public static void UpdateEntity(IDatabaseConnector db)
        {
            IDatabaseConnector connector = db;

            connector.Update();
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/DeleteEntity/*" />
        public static void DeleteEntity(IDatabaseConnector db)
        {
            IDatabaseConnector connector = db;

            connector.Delete();
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/AddEntity/*" />
        public static void AddEntity(IDatabaseConnector db)
        {
            IDatabaseConnector connector = db;

            connector.Add();
        }
        /// <include file="Documentation/StaticClassesDocumentation.xml" path="docs/members[@name='static-classes']/GetLastId/*" />
        public static int GetLastId(IDatabaseConnector db)
        {
            IDatabaseConnector connector = db;

            return connector.RetrieveLastId();
        }
    }
}
