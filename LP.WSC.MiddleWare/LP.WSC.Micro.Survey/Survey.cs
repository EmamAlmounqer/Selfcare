using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.Survey
{
    public class Survey
    {

        public bool SubmitRespondentAnswer(string email, string surveyType, string answer,string comment)
        {
            using (WSCEntities db = new WSCEntities())
            {
                db.CustomerSurvey.Add(new CustomerSurvey() { Answer = answer, Email = email, SurveyType = surveyType, Comment= comment });
                db.SaveChanges();
                return true;
            }
        }

    }
}
                

  
