namespace BlazorReportApp
{
    partial class DemoReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.DataAccess.Sql.SelectQuery selectQuery1 = new DevExpress.DataAccess.Sql.SelectQuery();
            DevExpress.DataAccess.Sql.Column column1 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression1 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Table table1 = new DevExpress.DataAccess.Sql.Table();
            DevExpress.DataAccess.Sql.Column column2 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression2 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column3 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression3 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column4 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression4 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column5 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression5 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column6 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression6 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column7 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression7 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column8 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression8 = new DevExpress.DataAccess.Sql.ColumnExpression();
            DevExpress.DataAccess.Sql.Column column9 = new DevExpress.DataAccess.Sql.Column();
            DevExpress.DataAccess.Sql.ColumnExpression columnExpression9 = new DevExpress.DataAccess.Sql.ColumnExpression();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DemoReport));
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.detailBand1 = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTableDetail = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRowDetail = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCellDate = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellNumber = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellDesc = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellAmount = new DevExpress.XtraReports.UI.XRTableCell();
            this.GroupHeader1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.xrLabelCustomer = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelCode = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabelEmail = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTableHeader = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRowHeader = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCellDateHeader = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellNumberHeader = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellDescHeader = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellAmountHeader = new DevExpress.XtraReports.UI.XRTableCell();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrLabelTitle = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.GroupFooter1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.xrLabelTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // topMarginBand1
            // 
            this.topMarginBand1.Name = "topMarginBand1";
            // 
            // bottomMarginBand1
            // 
            this.bottomMarginBand1.Name = "bottomMarginBand1";
            // 
            // detailBand1
            // 
            this.detailBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTableDetail});
            this.detailBand1.HeightF = 26.0417F;
            this.detailBand1.KeepTogether = true;
            this.detailBand1.Name = "detailBand1";
            // 
            // xrTableDetail
            // 
            this.xrTableDetail.Font = new DevExpress.Drawing.DXFont("Arial", 9F);
            this.xrTableDetail.LocationFloat = new DevExpress.Utils.PointFloat(20F, 0F);
            this.xrTableDetail.Name = "xrTableDetail";
            this.xrTableDetail.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRowDetail});
            this.xrTableDetail.SizeF = new System.Drawing.SizeF(630F, 25F);
            this.xrTableDetail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRowDetail
            // 
            this.xrTableRowDetail.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCellDate,
            this.xrTableCellNumber,
            this.xrTableCellDesc,
            this.xrTableCellAmount});
            this.xrTableRowDetail.Name = "xrTableRowDetail";
            this.xrTableRowDetail.Weight = 11.5D;
            // 
            // xrTableCellDate
            // 
            this.xrTableCellDate.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'{0:yyyy-MM-dd}\', [OrderDate])")});
            this.xrTableCellDate.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.xrTableCellDate.Name = "xrTableCellDate";
            this.xrTableCellDate.StylePriority.UseFont = false;
            this.xrTableCellDate.Weight = 0.30303030303030304D;
            // 
            // xrTableCellNumber
            // 
            this.xrTableCellNumber.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[OrderNumber]")});
            this.xrTableCellNumber.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.xrTableCellNumber.Name = "xrTableCellNumber";
            this.xrTableCellNumber.StylePriority.UseFont = false;
            this.xrTableCellNumber.Weight = 0.30303030303030304D;
            // 
            // xrTableCellDesc
            // 
            this.xrTableCellDesc.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Description]")});
            this.xrTableCellDesc.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.xrTableCellDesc.Name = "xrTableCellDesc";
            this.xrTableCellDesc.StylePriority.UseFont = false;
            this.xrTableCellDesc.Weight = 0.30303030303030304D;
            // 
            // xrTableCellAmount
            // 
            this.xrTableCellAmount.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'{0:c2}\', [Amount])")});
            this.xrTableCellAmount.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.xrTableCellAmount.Name = "xrTableCellAmount";
            this.xrTableCellAmount.StylePriority.UseFont = false;
            this.xrTableCellAmount.Weight = 0.13698630136986303D;
            // 
            // GroupHeader1
            // 
            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabelCustomer,
            this.xrLabelCode,
            this.xrLabelEmail,
            this.xrTableHeader});
            this.GroupHeader1.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("CustomerName", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)});
            this.GroupHeader1.HeightF = 67.91665F;
            this.GroupHeader1.Name = "GroupHeader1";
            // 
            // xrLabelCustomer
            // 
            this.xrLabelCustomer.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[CustomerName]")});
            this.xrLabelCustomer.Font = new DevExpress.Drawing.DXFont("Segoe UI", 16F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabelCustomer.LocationFloat = new DevExpress.Utils.PointFloat(20.00001F, 0F);
            this.xrLabelCustomer.Name = "xrLabelCustomer";
            this.xrLabelCustomer.SizeF = new System.Drawing.SizeF(182.5F, 33.00001F);
            this.xrLabelCustomer.StylePriority.UseFont = false;
            // 
            // xrLabelCode
            // 
            this.xrLabelCode.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat(\'Customer Code: \', [CustomerCode])")});
            this.xrLabelCode.Font = new DevExpress.Drawing.DXFont("Arial", 12F);
            this.xrLabelCode.LocationFloat = new DevExpress.Utils.PointFloat(202.5F, 10.00001F);
            this.xrLabelCode.Name = "xrLabelCode";
            this.xrLabelCode.SizeF = new System.Drawing.SizeF(213.5417F, 23F);
            this.xrLabelCode.StylePriority.UseFont = false;
            // 
            // xrLabelEmail
            // 
            this.xrLabelEmail.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat(\'Email: \', [Email])")});
            this.xrLabelEmail.Font = new DevExpress.Drawing.DXFont("Arial", 12F);
            this.xrLabelEmail.ForeColor = System.Drawing.Color.Gray;
            this.xrLabelEmail.LocationFloat = new DevExpress.Utils.PointFloat(423.9583F, 10.00001F);
            this.xrLabelEmail.Name = "xrLabelEmail";
            this.xrLabelEmail.SizeF = new System.Drawing.SizeF(226.0417F, 23F);
            this.xrLabelEmail.StylePriority.UseFont = false;
            // 
            // xrTableHeader
            // 
            this.xrTableHeader.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.xrTableHeader.Font = new DevExpress.Drawing.DXFont("Arial", 10F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableHeader.LocationFloat = new DevExpress.Utils.PointFloat(20F, 42.91665F);
            this.xrTableHeader.Name = "xrTableHeader";
            this.xrTableHeader.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRowHeader});
            this.xrTableHeader.SizeF = new System.Drawing.SizeF(630F, 25F);
            this.xrTableHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRowHeader
            // 
            this.xrTableRowHeader.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCellDateHeader,
            this.xrTableCellNumberHeader,
            this.xrTableCellDescHeader,
            this.xrTableCellAmountHeader});
            this.xrTableRowHeader.Name = "xrTableRowHeader";
            this.xrTableRowHeader.Weight = 11.5D;
            // 
            // xrTableCellDateHeader
            // 
            this.xrTableCellDateHeader.Font = new DevExpress.Drawing.DXFont("Arial", 11F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableCellDateHeader.Name = "xrTableCellDateHeader";
            this.xrTableCellDateHeader.StylePriority.UseFont = false;
            this.xrTableCellDateHeader.Text = "Order Date";
            this.xrTableCellDateHeader.Weight = 0.30303030303030304D;
            // 
            // xrTableCellNumberHeader
            // 
            this.xrTableCellNumberHeader.Font = new DevExpress.Drawing.DXFont("Arial", 11F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableCellNumberHeader.Name = "xrTableCellNumberHeader";
            this.xrTableCellNumberHeader.StylePriority.UseFont = false;
            this.xrTableCellNumberHeader.Text = "Order Number";
            this.xrTableCellNumberHeader.Weight = 0.30303030303030304D;
            // 
            // xrTableCellDescHeader
            // 
            this.xrTableCellDescHeader.Font = new DevExpress.Drawing.DXFont("Arial", 11F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableCellDescHeader.Name = "xrTableCellDescHeader";
            this.xrTableCellDescHeader.StylePriority.UseFont = false;
            this.xrTableCellDescHeader.Text = "Description";
            this.xrTableCellDescHeader.Weight = 0.30303030303030304D;
            // 
            // xrTableCellAmountHeader
            // 
            this.xrTableCellAmountHeader.Font = new DevExpress.Drawing.DXFont("Arial", 11F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableCellAmountHeader.Name = "xrTableCellAmountHeader";
            this.xrTableCellAmountHeader.StylePriority.UseFont = false;
            this.xrTableCellAmountHeader.Text = "Amount";
            this.xrTableCellAmountHeader.Weight = 0.13698630136986303D;
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "localhost_CustomerOrdersDB_Connection";
            this.sqlDataSource1.Name = "sqlDataSource1";
            columnExpression1.ColumnName = "CustomerID";
            table1.Name = "CustomerOrderSummary";
            columnExpression1.Table = table1;
            column1.Expression = columnExpression1;
            columnExpression2.ColumnName = "CustomerCode";
            columnExpression2.Table = table1;
            column2.Expression = columnExpression2;
            columnExpression3.ColumnName = "CustomerName";
            columnExpression3.Table = table1;
            column3.Expression = columnExpression3;
            columnExpression4.ColumnName = "Email";
            columnExpression4.Table = table1;
            column4.Expression = columnExpression4;
            columnExpression5.ColumnName = "OrderID";
            columnExpression5.Table = table1;
            column5.Expression = columnExpression5;
            columnExpression6.ColumnName = "OrderNumber";
            columnExpression6.Table = table1;
            column6.Expression = columnExpression6;
            columnExpression7.ColumnName = "OrderDate";
            columnExpression7.Table = table1;
            column7.Expression = columnExpression7;
            columnExpression8.ColumnName = "Description";
            columnExpression8.Table = table1;
            column8.Expression = columnExpression8;
            columnExpression9.ColumnName = "Amount";
            columnExpression9.Table = table1;
            column9.Expression = columnExpression9;
            selectQuery1.Columns.Add(column1);
            selectQuery1.Columns.Add(column2);
            selectQuery1.Columns.Add(column3);
            selectQuery1.Columns.Add(column4);
            selectQuery1.Columns.Add(column5);
            selectQuery1.Columns.Add(column6);
            selectQuery1.Columns.Add(column7);
            selectQuery1.Columns.Add(column8);
            selectQuery1.Columns.Add(column9);
            selectQuery1.Name = "CustomerOrderSummary";
            selectQuery1.Tables.Add(table1);
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            selectQuery1});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabelTitle});
            this.ReportHeader.HeightF = 44.37501F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrLabelTitle
            // 
            this.xrLabelTitle.Font = new DevExpress.Drawing.DXFont("Segoe UI", 22F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabelTitle.LocationFloat = new DevExpress.Utils.PointFloat(20.00001F, 0F);
            this.xrLabelTitle.Name = "xrLabelTitle";
            this.xrLabelTitle.SizeF = new System.Drawing.SizeF(575F, 40F);
            this.xrLabelTitle.StylePriority.UseFont = false;
            this.xrLabelTitle.Text = "Customer Orders Summary Report";
            this.xrLabelTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // PageHeader
            // 
            this.PageHeader.Name = "PageHeader";
            // 
            // GroupFooter1
            // 
            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabelTotal});
            this.GroupFooter1.HeightF = 30F;
            this.GroupFooter1.Name = "GroupFooter1";
            // 
            // xrLabelTotal
            // 
            this.xrLabelTotal.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Total: {0:c2}\', sumSum([Amount]))")});
            this.xrLabelTotal.Font = new DevExpress.Drawing.DXFont("Segoe UI", 10F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabelTotal.LocationFloat = new DevExpress.Utils.PointFloat(430.2083F, 7.000001F);
            this.xrLabelTotal.Name = "xrLabelTotal";
            this.xrLabelTotal.SizeF = new System.Drawing.SizeF(209.7917F, 23F);
            this.xrLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // PageFooter
            // 
            this.PageFooter.Name = "PageFooter";
            // 
            // DemoReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.topMarginBand1,
            this.bottomMarginBand1,
            this.detailBand1,
            this.GroupHeader1,
            this.ReportHeader,
            this.GroupFooter1,
            this.PageFooter});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.DataMember = "CustomerOrderSummary";
            this.DataSource = this.sqlDataSource1;
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Version = "25.1";
            ((System.ComponentModel.ISupportInitialize)(this.xrTableDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
        #endregion

        private DevExpress.XtraReports.UI.TopMarginBand topMarginBand1;
        private DevExpress.XtraReports.UI.BottomMarginBand bottomMarginBand1;
        private DevExpress.XtraReports.UI.DetailBand detailBand1;
        private DevExpress.XtraReports.UI.GroupHeaderBand GroupHeader1;
        private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.GroupFooterBand GroupFooter1;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;
        private DevExpress.XtraReports.UI.XRLabel xrLabelTitle;
        private DevExpress.XtraReports.UI.XRLabel xrLabelCustomer;
        private DevExpress.XtraReports.UI.XRLabel xrLabelCode;
        private DevExpress.XtraReports.UI.XRLabel xrLabelEmail;
        private DevExpress.XtraReports.UI.XRTable xrTableHeader;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRowHeader;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDateHeader;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellNumberHeader;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDescHeader;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellAmountHeader;
        private DevExpress.XtraReports.UI.XRTable xrTableDetail;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRowDetail;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDate;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellNumber;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDesc;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellAmount;
        private DevExpress.XtraReports.UI.XRLabel xrLabelTotal;
    }
}
