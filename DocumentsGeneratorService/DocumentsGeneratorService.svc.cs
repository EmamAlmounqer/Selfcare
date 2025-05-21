using DocumentsGenerator;

namespace DocumentsGeneratorService
{
    public class DocumentsGeneratorService : IDocumentsGeneratorService
    {
        public AccountStatementResponse AccountStatementPDF(AccountStatementData accountStatementData)
        {
            AccountStatementPDF documentGenerator = new AccountStatementPDF();
            return null;
        }


        public TaxInvoiceResponse SalesTaxInvoicePDF(TaxInvoiceRequest taxInvoiceRequest)
        {
            TaxInvoice documentGenerator = new TaxInvoice();
            return documentGenerator.SalesTaxInvoice(taxInvoiceRequest);
        }

        public AccountStatementResponse AccountStatementPDF_AR(AccountStatementData accountStatementData)
        {
          
            AccountStatementPDF documentGenerator = new AccountStatementPDF();
            return null;
        }

        public UsageSummaryPDFResponse UsageSummarypdf(UsageSummaryPDFDetails UsageSummaryPDFData)
        {
            UsageSummaryPDF documentGenerator = new UsageSummaryPDF();
            return null;
        }
    }
}
