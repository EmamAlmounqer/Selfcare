using System;
using System.Reflection;

namespace LP.WSC.Micro.NBO.CancelReservation.API.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}