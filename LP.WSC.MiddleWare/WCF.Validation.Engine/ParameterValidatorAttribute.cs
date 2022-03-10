using System;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Linq;
namespace WCF.Validation.Engine
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Interface)]
    public sealed class ParameterValidatorAttribute : Attribute, IOperationBehavior, IContractBehavior
    {
        public ParameterValidatorAttribute()
        {
            ThrowErrorOnFirstError = false;
            ThrowErrorAfterValidation = true;
        }

        public bool ThrowErrorOnFirstError { get; set; }
        public bool ThrowErrorAfterValidation { get; set; }

        #region -- IContractBehavior Members --
        public void Validate(OperationDescription description)
        {
        }

        public void AddBindingParameters(OperationDescription description, BindingParameterCollection parameters)
        {
        }

        public void ApplyClientBehavior(OperationDescription description, ClientOperation proxy)
        {
        }

        public void ApplyDispatchBehavior(OperationDescription description, DispatchOperation dispatch)
        {
            dispatch.ParameterInspectors.Add(new ParameterValidatorBehavior(ThrowErrorOnFirstError, ThrowErrorAfterValidation));
        }
        #endregion

        #region -- IContractBehavior Members --
        public void Validate(ContractDescription contractDescription, ServiceEndpoint endpoint)
        {
        }

        public void ApplyClientBehavior(ContractDescription contractDescription, ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
        }

        public void AddBindingParameters(ContractDescription contractDescription, ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyDispatchBehavior(ContractDescription contractDescription, ServiceEndpoint endpoint, DispatchRuntime dispatchRuntime)
        {
            foreach (DispatchOperation op in dispatchRuntime.Operations)
            {
                op.ParameterInspectors.Add(new ParameterValidatorBehavior(ThrowErrorOnFirstError, ThrowErrorAfterValidation));
            }

        

            //foreach (var operation in endpoint.Contract.Operations)
            //{
            //    string[] inputParamNames = operation.Messages[0].Body.Parts
            //        .OrderBy(mpd => mpd.Index)
            //        .Select(mpd => mpd.Name)
            //        .ToArray();

            //    string[] outputParamNames = null;
            //    if (operation.Messages.Count > 1)
            //    {
            //        outputParamNames = operation.Messages[1].Body.Parts
            //            .OrderBy(mpd => mpd.Index)
            //            .Select(mpd => mpd.Name)
            //            .ToArray();
            //    }

            //    ParameterValidatorBehavior inspector = new ParameterValidatorBehavior(inputParamNames, outputParamNames);
            //    dispatchRuntime.Operations[operation.Name].ParameterInspectors.Add(inspector);
            //}

        }
        #endregion
    }
}