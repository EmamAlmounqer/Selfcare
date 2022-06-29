using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Mail;
using System.Web;

namespace LP.WSC.Micro.ExternalApis.V2
{
    /// <summary>
    /// Helpers
    /// </summary>
    public static class Helpers
    {
        /// <summary>
        /// Check if input string is email address
        /// </summary>
        /// <param name="email">Input string with email address</param>
        /// <returns></returns>
        public static bool IsValidEmailAddress(string email)
        {
            try
            {
                var mailAddress = new MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public class ExpressionParameterReplacer : ExpressionVisitor
        {
            private IDictionary<ParameterExpression, ParameterExpression> ParameterReplacements { get; set; }

            public ExpressionParameterReplacer
            (IList<ParameterExpression> fromParameters, IList<ParameterExpression> toParameters)
            {
                ParameterReplacements = new Dictionary<ParameterExpression, ParameterExpression>();

                for (int i = 0; i != fromParameters.Count && i != toParameters.Count; i++)
                { ParameterReplacements.Add(fromParameters[i], toParameters[i]); }
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                ParameterExpression replacement;

                if (ParameterReplacements.TryGetValue(node, out replacement))
                { node = replacement; }

                return base.VisitParameter(node);
            }
        }

    }
}