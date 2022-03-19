using System;
using System.Linq;
using System.ServiceModel.Description;
using WCF.Validation.Engine;

namespace LP.WSC.BusinessLogic.Modules.SessionsManagement
{
    internal class CustomDataOperationBehavior : Attribute, IOperationBehavior
    {
        public void AddBindingParameters(OperationDescription operationDescription, System.ServiceModel.Channels.BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyClientBehavior(OperationDescription operationDescription, System.ServiceModel.Dispatcher.ClientOperation clientOperation)
        {
        }

        public void ApplyDispatchBehavior(OperationDescription operationDescription, System.ServiceModel.Dispatcher.DispatchOperation dispatchOperation)
        {
            foreach (var operation in operationDescription.DeclaringContract.Operations)
            {
                string[] inputParamNames = operation.Messages[0].Body.Parts
                    .OrderBy(mpd => mpd.Index)
                    .Select(mpd => mpd.Name)
                    .ToArray();
                string[] outputParamNames = null;
                if (operation.Messages.Count > 1)
                {
                    outputParamNames = operation.Messages[1].Body.Parts
                        .OrderBy(mpd => mpd.Index)
                        .Select(mpd => mpd.Name)
                        .ToArray();
                }

                ParameterInspection inspector = new ParameterInspection(inputParamNames, outputParamNames);
                dispatchOperation.ParameterInspectors.Add(inspector);

                var Validatorinspector = new ParameterValidatorBehavior(inputParamNames, outputParamNames);
                dispatchOperation.ParameterInspectors.Add(Validatorinspector);
            }
        }

        public void Validate(OperationDescription operationDescription)
        {
        }
    }
}