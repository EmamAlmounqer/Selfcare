using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.Survey
{
    public class Survey
    {

        public bool SubmitRespondentAnswer(string email, string surveyType, string answer, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Result = true;
            return true;
            }
        }

    }
}
                

  
