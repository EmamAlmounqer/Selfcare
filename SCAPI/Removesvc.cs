using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SCAPI
{
    public class Removesvc : IHttpModule
    {
        public void Dispose()
        {
        }
        public void Init(HttpApplication context)
        {
            context.BeginRequest += delegate
            {
                HttpContext cxt = HttpContext.Current;
                string path = cxt.Request.AppRelativeCurrentExecutionFilePath;

                bool LogoutParam = false;
                if (cxt.Request.Path.ToLower().Contains("/logout"))
                {
                    if (cxt.Request.Path.ToLower().Contains("/logout?AllSessions="))
                    {
                        LogoutParam = true;
                    }
                }

                int i = path.IndexOf('/', 0) + 1;
                if (i > 0 && path.ToUpper().Contains("API") && !path.ToUpper().Contains(".SVC"))
                {
                    int index = path.ToUpper().IndexOf("API") + 3;
                    if (!LogoutParam)
                    {
                        cxt.RewritePath(path.Insert(index, ".svc"));
                    }
                    else
                    {
                        cxt.RewritePath(path.Insert(index, ".svc") + "?AllSessions=false");
                    }
                }
            };
        }
    }
}