using DocumentsGenerator;

namespace DocumentsGeneratorService
{
    public class DocumentsGeneratorService : IDocumentsGeneratorService
    {
        public AccountStatementResponse AccountStatementPDF(AccountStatementRequest accountStatementRequest)
        {
            AccountStatementPDF documentGenerator = new AccountStatementPDF();
            return documentGenerator.AccountStatement(accountStatementRequest);
        }


        public TaxInvoiceResponse SalesTaxInvoicePDF(TaxInvoiceRequest taxInvoiceRequest)
        {
            TaxInvoice documentGenerator = new TaxInvoice();
            return documentGenerator.SalesTaxInvoice(taxInvoiceRequest);
        }
    }
}
