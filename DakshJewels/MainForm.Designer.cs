namespace DakshJewels
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem masterToolStripMenuItem;
        private ToolStripMenuItem stockToolStripMenuItem;
        private ToolStripMenuItem saleToolStripMenuItem;
        private ToolStripMenuItem approvalToolStripMenuItem;
        private ToolStripMenuItem purchaseSalesToolStripMenuItem;
        private ToolStripMenuItem utilitiesToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;

        // Stock submenu items
        private ToolStripMenuItem stockSheetToolStripMenuItem;
        private ToolStripMenuItem findDetailsWithSalesToolStripMenuItem;
        private ToolStripMenuItem jewelleryStockSummaryToolStripMenuItem;
        private ToolStripMenuItem rawStockSummaryToolStripMenuItem;
        private ToolStripMenuItem stockTallyReportToolStripMenuItem;

        // Sale submenu items
        private ToolStripMenuItem salesInvoiceToolStripMenuItem;
        private ToolStripMenuItem invoiceDetailsToolStripMenuItem;
        private ToolStripMenuItem saleSheetToolStripMenuItem;
        private ToolStripMenuItem saleSheetDetailsToolStripMenuItem;
        private ToolStripMenuItem saleQuotationToolStripMenuItem;
        private ToolStripMenuItem salesQuotationDetailsToolStripMenuItem;

        // Approval submenu items
        private ToolStripMenuItem approvalSheetToolStripMenuItem;
        private ToolStripMenuItem appDetailsToolStripMenuItem;
        private ToolStripMenuItem exportInvoiceToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            masterToolStripMenuItem = new ToolStripMenuItem();
            stockToolStripMenuItem = new ToolStripMenuItem();
            stockSheetToolStripMenuItem = new ToolStripMenuItem();
            findDetailsWithSalesToolStripMenuItem = new ToolStripMenuItem();
            jewelleryStockSummaryToolStripMenuItem = new ToolStripMenuItem();
            rawStockSummaryToolStripMenuItem = new ToolStripMenuItem();
            stockTallyReportToolStripMenuItem = new ToolStripMenuItem();
            saleToolStripMenuItem = new ToolStripMenuItem();
            salesInvoiceToolStripMenuItem = new ToolStripMenuItem();
            invoiceDetailsToolStripMenuItem = new ToolStripMenuItem();
            saleSheetToolStripMenuItem = new ToolStripMenuItem();
            saleSheetDetailsToolStripMenuItem = new ToolStripMenuItem();
            saleQuotationToolStripMenuItem = new ToolStripMenuItem();
            salesQuotationDetailsToolStripMenuItem = new ToolStripMenuItem();
            approvalToolStripMenuItem = new ToolStripMenuItem();
            approvalSheetToolStripMenuItem = new ToolStripMenuItem();
            appDetailsToolStripMenuItem = new ToolStripMenuItem();
            exportInvoiceToolStripMenuItem = new ToolStripMenuItem();
            purchaseSalesToolStripMenuItem = new ToolStripMenuItem();
            utilitiesToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { masterToolStripMenuItem, stockToolStripMenuItem, saleToolStripMenuItem, approvalToolStripMenuItem, purchaseSalesToolStripMenuItem, utilitiesToolStripMenuItem, exitToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            // 
            // masterToolStripMenuItem
            // 
            masterToolStripMenuItem.Name = "masterToolStripMenuItem";
            masterToolStripMenuItem.Size = new Size(68, 24);
            masterToolStripMenuItem.Text = "Master";
            // 
            // stockToolStripMenuItem
            // 
            stockToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stockSheetToolStripMenuItem, findDetailsWithSalesToolStripMenuItem, jewelleryStockSummaryToolStripMenuItem, rawStockSummaryToolStripMenuItem, stockTallyReportToolStripMenuItem });
            stockToolStripMenuItem.Name = "stockToolStripMenuItem";
            stockToolStripMenuItem.Size = new Size(59, 24);
            stockToolStripMenuItem.Text = "Stock";
            // 
            // stockSheetToolStripMenuItem
            // 
            stockSheetToolStripMenuItem.Name = "stockSheetToolStripMenuItem";
            stockSheetToolStripMenuItem.Size = new Size(258, 26);
            stockSheetToolStripMenuItem.Text = "Stock Sheet";
            // 
            // findDetailsWithSalesToolStripMenuItem
            // 
            findDetailsWithSalesToolStripMenuItem.Name = "findDetailsWithSalesToolStripMenuItem";
            findDetailsWithSalesToolStripMenuItem.Size = new Size(258, 26);
            findDetailsWithSalesToolStripMenuItem.Text = "Find Details With Sales";
            // 
            // jewelleryStockSummaryToolStripMenuItem
            // 
            jewelleryStockSummaryToolStripMenuItem.Name = "jewelleryStockSummaryToolStripMenuItem";
            jewelleryStockSummaryToolStripMenuItem.Size = new Size(258, 26);
            jewelleryStockSummaryToolStripMenuItem.Text = "Jewellery Stock Summary";
            // 
            // rawStockSummaryToolStripMenuItem
            // 
            rawStockSummaryToolStripMenuItem.Name = "rawStockSummaryToolStripMenuItem";
            rawStockSummaryToolStripMenuItem.Size = new Size(258, 26);
            rawStockSummaryToolStripMenuItem.Text = "Raw Stock Summary";
            // 
            // stockTallyReportToolStripMenuItem
            // 
            stockTallyReportToolStripMenuItem.Name = "stockTallyReportToolStripMenuItem";
            stockTallyReportToolStripMenuItem.Size = new Size(258, 26);
            stockTallyReportToolStripMenuItem.Text = "Stock Tally Report";
            // 
            // saleToolStripMenuItem
            // 
            saleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salesInvoiceToolStripMenuItem, invoiceDetailsToolStripMenuItem, saleSheetToolStripMenuItem, saleSheetDetailsToolStripMenuItem, saleQuotationToolStripMenuItem, salesQuotationDetailsToolStripMenuItem });
            saleToolStripMenuItem.Name = "saleToolStripMenuItem";
            saleToolStripMenuItem.Size = new Size(51, 24);
            saleToolStripMenuItem.Text = "Sale";
            // 
            // salesInvoiceToolStripMenuItem
            // 
            salesInvoiceToolStripMenuItem.Name = "salesInvoiceToolStripMenuItem";
            salesInvoiceToolStripMenuItem.Size = new Size(247, 26);
            salesInvoiceToolStripMenuItem.Text = "Sales Invoice";
            // 
            // invoiceDetailsToolStripMenuItem
            // 
            invoiceDetailsToolStripMenuItem.Name = "invoiceDetailsToolStripMenuItem";
            invoiceDetailsToolStripMenuItem.Size = new Size(247, 26);
            invoiceDetailsToolStripMenuItem.Text = "Invoice Details";
            // 
            // saleSheetToolStripMenuItem
            // 
            saleSheetToolStripMenuItem.Name = "saleSheetToolStripMenuItem";
            saleSheetToolStripMenuItem.Size = new Size(247, 26);
            saleSheetToolStripMenuItem.Text = "Sale Sheet";
            // 
            // saleSheetDetailsToolStripMenuItem
            // 
            saleSheetDetailsToolStripMenuItem.Name = "saleSheetDetailsToolStripMenuItem";
            saleSheetDetailsToolStripMenuItem.Size = new Size(247, 26);
            saleSheetDetailsToolStripMenuItem.Text = "Sale Sheet Details";
            // 
            // saleQuotationToolStripMenuItem
            // 
            saleQuotationToolStripMenuItem.Name = "saleQuotationToolStripMenuItem";
            saleQuotationToolStripMenuItem.Size = new Size(247, 26);
            saleQuotationToolStripMenuItem.Text = "Sale Quotation";
            // 
            // salesQuotationDetailsToolStripMenuItem
            // 
            salesQuotationDetailsToolStripMenuItem.Name = "salesQuotationDetailsToolStripMenuItem";
            salesQuotationDetailsToolStripMenuItem.Size = new Size(247, 26);
            salesQuotationDetailsToolStripMenuItem.Text = "Sales Quotation Details";
            // 
            // approvalToolStripMenuItem
            // 
            approvalToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { approvalSheetToolStripMenuItem, appDetailsToolStripMenuItem, exportInvoiceToolStripMenuItem });
            approvalToolStripMenuItem.Name = "approvalToolStripMenuItem";
            approvalToolStripMenuItem.Size = new Size(84, 24);
            approvalToolStripMenuItem.Text = "Approval";
            // 
            // approvalSheetToolStripMenuItem
            // 
            approvalSheetToolStripMenuItem.Name = "approvalSheetToolStripMenuItem";
            approvalSheetToolStripMenuItem.Size = new Size(203, 26);
            approvalSheetToolStripMenuItem.Text = "Approval Sheet";
            // 
            // appDetailsToolStripMenuItem
            // 
            appDetailsToolStripMenuItem.Name = "appDetailsToolStripMenuItem";
            appDetailsToolStripMenuItem.Size = new Size(203, 26);
            appDetailsToolStripMenuItem.Text = "Approval Details";
            // 
            // exportInvoiceToolStripMenuItem
            // 
            exportInvoiceToolStripMenuItem.Name = "exportInvoiceToolStripMenuItem";
            exportInvoiceToolStripMenuItem.Size = new Size(203, 26);
            exportInvoiceToolStripMenuItem.Text = "Export Invoice";
            // 
            // purchaseSalesToolStripMenuItem
            // 
            purchaseSalesToolStripMenuItem.Name = "purchaseSalesToolStripMenuItem";
            purchaseSalesToolStripMenuItem.Size = new Size(121, 24);
            purchaseSalesToolStripMenuItem.Text = "Purchase/Sales";
            // 
            // utilitiesToolStripMenuItem
            // 
            utilitiesToolStripMenuItem.Name = "utilitiesToolStripMenuItem";
            utilitiesToolStripMenuItem.Size = new Size(73, 24);
            utilitiesToolStripMenuItem.Text = "Utilities";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(47, 24);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
