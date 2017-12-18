using DocumentsGenerator;

using System.ServiceModel;


namespace DocumentsGeneratorService
{
    [ServiceContract]
    public interface IDocumentsGeneratorService
    {
        [OperationContract]
        AccountStatementResponse AccountStatementPDF(AccountStatementRequest accountStatementRequest);

        [OperationContract]
        TaxInvoiceResponse SalesTaxInvoicePDF(TaxInvoiceRequest taxInvoiceRequest);
    }
}
