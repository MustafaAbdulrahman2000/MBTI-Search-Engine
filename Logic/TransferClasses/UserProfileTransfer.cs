using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.TransferClasses
{
    /// <include file="Documentation/TransferClassesDocumentation.xml" path='docs/members[@name="transfer"]/UserProfileTransfer/*' />
    public class UserProfileTransfer : ITransfer
    {
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/Create/*' />
        public ITransferEntity Create(IEnumerable<IDatabaseEntity> entities)
        {
            var entity1 = entities.ElementAt(0) as UserProfileEntity;
            var entity2 = entities.ElementAt(1) as UserAccountEntity;

            var transfer = new UserProfileDataTransfer
            {
                 UserId =  entity1.UserId,
                 UserRealName = entity1.UserRealName,  
                 UserBirthDate = entity1.UserBirthDate,
                 UserEmail = entity1.UserEmail,  
                 UserPhone = entity1.UserPhone,  
                 UserGender = entity1.UserGender,  
                 UserAddress = entity1.UserAddress,  
                 UserEducation = entity1.UserEducation,  
                 UserJobTitle = entity1.UserJobTitle,  
                 UserMaritalStatus = entity1.UserMaritalStatus,
                TestId = entity1.TestId,
                TypeId = entity1.TypeId,
                UserAccountName = entity2.UserAccountName,  
                UserAccountPassword = entity2.UserAccountPassword
            };

            return transfer;
        }
        /// <include file="Documentation/InterfacesDocumentation.xml" path='docs/members[@name="interfaces"]/RetrieveAllTransfer/*' />
        public IEnumerable<ITransferEntity> RetrieveAll()
        {
            IDatabaseConnector db1 = new UserProfileBehavior();
            IDatabaseConnector db2 = new UserAccountBehavior();

            var entities1 = db1.RetrieveAll() as IEnumerable<UserProfileEntity>;
            var entities2 = db2.RetrieveAll() as IEnumerable<UserAccountEntity>;

            var transfers = new List<UserProfileDataTransfer>();

            foreach (var entity in entities1)
            {
                var account = entities2.ElementAt(entity.UserId - 1);

                var entities = new List<IDatabaseEntity> { entity, account };

                var temp = Create(entities) as UserProfileDataTransfer;
                
                transfers.Add(temp);
            }

            return transfers;
        }
    }
}
