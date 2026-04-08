using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.StoreFront.API
{
    /// <summary>
    /// Visibility types for cards are used to control their display based on the specific process
    /// </summary>
    public enum VisibilityTypesForCards
    {
        /// <summary>
        /// only the relevant cards for normal onboarding are displayed
        /// </summary>
        Onboarding = 1,
        /// <summary>
        ///  only the relevant cards for family onboarding are displayed
        /// </summary>
        FamilyOnboarding = 2,
        /// <summary>
        ///  only the relevant cards for logged in users are displayed
        /// </summary>
        LoggedInUsers = 3

    }

    public enum Screens
    {

        StoreFront = 1,
        Plans = 2

    }
}