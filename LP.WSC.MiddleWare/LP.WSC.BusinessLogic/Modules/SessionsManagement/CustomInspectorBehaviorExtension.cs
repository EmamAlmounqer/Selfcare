using System;
using System.ServiceModel.Configuration;

namespace LP.WSC.BusinessLogic.Modules.SessionsManagement
{
    public class CustomInspectorBehaviorExtension : BehaviorExtensionElement
    {
        protected override object CreateBehavior()
        {
            return new CustomInspectorBehavior();
        }

        public override Type BehaviorType
        {
            get { return typeof(CustomInspectorBehavior); }
        }
    }
}