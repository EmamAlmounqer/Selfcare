using System;
using System.Reflection;

namespace LP.WSC.Micro.NBO.GetBookedNumbers.API.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}