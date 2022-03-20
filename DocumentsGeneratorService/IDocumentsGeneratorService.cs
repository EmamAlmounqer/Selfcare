using DocumentsGenerator;

using System.ServiceModel;


namespace DocumentsGeneratorService
{
    [ServiceContract]
    public interface IDocumentsGeneratorService
    {
        [OperationContract]
        AccountStatementResponse AccountStatementPDF(AccountStatementData accountStatementData);

        [OperationContract]
        TaxInvoiceResponse SalesTaxInvoicePDF(TaxInvoiceRequest taxInvoiceRequest);

        [OperationContract]
        AccountStatementResponse AccountStatementPDF_AR(AccountStatementData accountStatementData);

        [OperationContract]
        UsageSummaryPDFResponse UsageSummarypdf(UsageSummaryPDFDetails UsageSummaryPDFData);
    }
}
