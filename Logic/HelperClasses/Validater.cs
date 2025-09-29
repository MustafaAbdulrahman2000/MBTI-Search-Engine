using MBTI_Search_Engine.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBTI_Search_Engine.Logic.HelperClasses
{
    public class Validater
    {
        private IValidater _entity;

        public Validater(IValidater entity)
        {
            _entity = entity;   
        }

        public String Check()
        {
            return _entity.Check();
        }
    }
}
