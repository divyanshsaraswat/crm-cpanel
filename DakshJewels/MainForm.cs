using System.Windows.Forms;

namespace DakshJewels
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void StockSheet_Click(object sender, EventArgs e) => new StockSheetForm().Show();
        private void FindDetailsWithSales_Click(object sender, EventArgs e) => new FindDetailsWithSalesForm().Show();
        private void JewelleryStockSummary_Click(object sender, EventArgs e) => new JewelleryStockSummaryForm().Show();
        private void RawStockSummary_Click(object sender, EventArgs e) => new RawStockSummaryForm().Show();
        private void StockTallyReport_Click(object sender, EventArgs e) => new StockTallyReportForm().Show();

        private void SalesInvoice_Click(object sender, EventArgs e) => new SalesInvoiceForm().Show();
        private void InvoiceDetails_Click(object sender, EventArgs e) => new InvoiceDetailsForm().Show();
        private void SaleSheet_Click(object sender, EventArgs e) => new SaleSheetForm().Show();
        private void SaleSheetDetails_Click(object sender, EventArgs e) => new SaleSheetDetailsForm().Show();
        private void SaleQuotation_Click(object sender, EventArgs e) => new SaleQuotationForm().Show();
        private void SalesQuotationDetails_Click(object sender, EventArgs e) => new SalesQuotationDetailsForm().Show();

        private void ApprovalSheet_Click(object sender, EventArgs e) => new ApprovalSheetForm().Show();
        private void AppDetails_Click(object sender, EventArgs e) => new AppDetailsForm().Show();
        private void ExportInvoice_Click(object sender, EventArgs e) => new ExportInvoiceForm().Show();

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

