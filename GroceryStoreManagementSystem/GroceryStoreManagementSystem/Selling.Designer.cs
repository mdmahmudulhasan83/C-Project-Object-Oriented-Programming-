
namespace GroceryStoreManagementSystem
{
    partial class SellingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SellingForm));
            this.panelSelling = new System.Windows.Forms.Panel();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.textBoxRemains = new System.Windows.Forms.TextBox();
            this.labelRemains = new System.Windows.Forms.Label();
            this.buttonRefreshSelling = new System.Windows.Forms.Button();
            this.textBoxTotal = new System.Windows.Forms.TextBox();
            this.TotalFSLI = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.buttonAddOrder = new System.Windows.Forms.Button();
            this.dataGridViewSelling = new System.Windows.Forms.DataGridView();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.buttonXFromSelling = new System.Windows.Forms.Button();
            this.labelDateFSLI2 = new System.Windows.Forms.Label();
            this.comboBoxCategoryFSLI = new System.Windows.Forms.ComboBox();
            this.labelSelling = new System.Windows.Forms.Label();
            this.dataGridViewNamePrice = new System.Windows.Forms.DataGridView();
            this.textBoxQuantity = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelQuantityFSLI = new System.Windows.Forms.Label();
            this.labelPriceFSLI = new System.Windows.Forms.Label();
            this.labelNameFSLI = new System.Windows.Forms.Label();
            this.labelDateFSLI1 = new System.Windows.Forms.Label();
            this.printDocumentSellings = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialogSelling = new System.Windows.Forms.PrintPreviewDialog();
            this.panelSelling.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSelling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNamePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSelling
            // 
            this.panelSelling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panelSelling.Controls.Add(this.buttonPrint);
            this.panelSelling.Controls.Add(this.textBoxRemains);
            this.panelSelling.Controls.Add(this.labelRemains);
            this.panelSelling.Controls.Add(this.buttonRefreshSelling);
            this.panelSelling.Controls.Add(this.textBoxTotal);
            this.panelSelling.Controls.Add(this.TotalFSLI);
            this.panelSelling.Controls.Add(this.dateTimePicker1);
            this.panelSelling.Controls.Add(this.buttonAddOrder);
            this.panelSelling.Controls.Add(this.dataGridViewSelling);
            this.panelSelling.Controls.Add(this.dateTimePicker2);
            this.panelSelling.Controls.Add(this.buttonXFromSelling);
            this.panelSelling.Controls.Add(this.labelDateFSLI2);
            this.panelSelling.Controls.Add(this.comboBoxCategoryFSLI);
            this.panelSelling.Controls.Add(this.labelSelling);
            this.panelSelling.Controls.Add(this.dataGridViewNamePrice);
            this.panelSelling.Controls.Add(this.textBoxQuantity);
            this.panelSelling.Controls.Add(this.textBoxPrice);
            this.panelSelling.Controls.Add(this.textBoxName);
            this.panelSelling.Controls.Add(this.labelQuantityFSLI);
            this.panelSelling.Controls.Add(this.labelPriceFSLI);
            this.panelSelling.Controls.Add(this.labelNameFSLI);
            this.panelSelling.Controls.Add(this.labelDateFSLI1);
            this.panelSelling.Location = new System.Drawing.Point(53, 0);
            this.panelSelling.Name = "panelSelling";
            this.panelSelling.Size = new System.Drawing.Size(1138, 700);
            this.panelSelling.TabIndex = 0;
            // 
            // buttonPrint
            // 
            this.buttonPrint.Location = new System.Drawing.Point(989, 287);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(75, 31);
            this.buttonPrint.TabIndex = 33;
            this.buttonPrint.Text = "Print";
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // textBoxRemains
            // 
            this.textBoxRemains.Location = new System.Drawing.Point(140, 181);
            this.textBoxRemains.Name = "textBoxRemains";
            this.textBoxRemains.Size = new System.Drawing.Size(100, 26);
            this.textBoxRemains.TabIndex = 32;
            // 
            // labelRemains
            // 
            this.labelRemains.AutoSize = true;
            this.labelRemains.Location = new System.Drawing.Point(45, 181);
            this.labelRemains.Name = "labelRemains";
            this.labelRemains.Size = new System.Drawing.Size(81, 20);
            this.labelRemains.TabIndex = 31;
            this.labelRemains.Text = "Remanins";
            // 
            // buttonRefreshSelling
            // 
            this.buttonRefreshSelling.Location = new System.Drawing.Point(356, 18);
            this.buttonRefreshSelling.Name = "buttonRefreshSelling";
            this.buttonRefreshSelling.Size = new System.Drawing.Size(75, 32);
            this.buttonRefreshSelling.TabIndex = 30;
            this.buttonRefreshSelling.Text = "Refresh";
            this.buttonRefreshSelling.UseVisualStyleBackColor = true;
            this.buttonRefreshSelling.Click += new System.EventHandler(this.buttonRefreshSelling_Click);
            // 
            // textBoxTotal
            // 
            this.textBoxTotal.Location = new System.Drawing.Point(140, 229);
            this.textBoxTotal.Name = "textBoxTotal";
            this.textBoxTotal.Size = new System.Drawing.Size(100, 26);
            this.textBoxTotal.TabIndex = 29;
            // 
            // TotalFSLI
            // 
            this.TotalFSLI.AutoSize = true;
            this.TotalFSLI.Location = new System.Drawing.Point(45, 232);
            this.TotalFSLI.Name = "TotalFSLI";
            this.TotalFSLI.Size = new System.Drawing.Size(44, 20);
            this.TotalFSLI.TabIndex = 26;
            this.TotalFSLI.Text = "Total";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(140, 287);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(292, 26);
            this.dateTimePicker1.TabIndex = 25;
            // 
            // buttonAddOrder
            // 
            this.buttonAddOrder.Location = new System.Drawing.Point(680, 287);
            this.buttonAddOrder.Name = "buttonAddOrder";
            this.buttonAddOrder.Size = new System.Drawing.Size(95, 31);
            this.buttonAddOrder.TabIndex = 24;
            this.buttonAddOrder.Text = "Add Record";
            this.buttonAddOrder.UseVisualStyleBackColor = true;
            this.buttonAddOrder.Click += new System.EventHandler(this.buttonAddOrder_Click);
            // 
            // dataGridViewSelling
            // 
            this.dataGridViewSelling.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSelling.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSelling.Location = new System.Drawing.Point(356, 56);
            this.dataGridViewSelling.Name = "dataGridViewSelling";
            this.dataGridViewSelling.RowHeadersWidth = 62;
            this.dataGridViewSelling.RowTemplate.Height = 28;
            this.dataGridViewSelling.Size = new System.Drawing.Size(747, 199);
            this.dataGridViewSelling.TabIndex = 23;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(768, 502);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(296, 26);
            this.dateTimePicker2.TabIndex = 21;
            this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // buttonXFromSelling
            // 
            this.buttonXFromSelling.BackColor = System.Drawing.Color.Red;
            this.buttonXFromSelling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonXFromSelling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXFromSelling.Location = new System.Drawing.Point(1058, 13);
            this.buttonXFromSelling.Name = "buttonXFromSelling";
            this.buttonXFromSelling.Size = new System.Drawing.Size(45, 37);
            this.buttonXFromSelling.TabIndex = 20;
            this.buttonXFromSelling.Text = "X";
            this.buttonXFromSelling.UseVisualStyleBackColor = false;
            this.buttonXFromSelling.Click += new System.EventHandler(this.buttonXFromSelling_Click);
            // 
            // labelDateFSLI2
            // 
            this.labelDateFSLI2.AutoSize = true;
            this.labelDateFSLI2.Location = new System.Drawing.Point(609, 502);
            this.labelDateFSLI2.Name = "labelDateFSLI2";
            this.labelDateFSLI2.Size = new System.Drawing.Size(120, 20);
            this.labelDateFSLI2.TabIndex = 16;
            this.labelDateFSLI2.Text = "Search by date:";
            // 
            // comboBoxCategoryFSLI
            // 
            this.comboBoxCategoryFSLI.FormattingEnabled = true;
            this.comboBoxCategoryFSLI.Items.AddRange(new object[] {
            "Fruit",
            "Juice",
            "Meat",
            "Frozen Food",
            "Bread",
            "Sea food",
            "Soups"});
            this.comboBoxCategoryFSLI.Location = new System.Drawing.Point(37, 376);
            this.comboBoxCategoryFSLI.Name = "comboBoxCategoryFSLI";
            this.comboBoxCategoryFSLI.Size = new System.Drawing.Size(163, 28);
            this.comboBoxCategoryFSLI.TabIndex = 12;
            this.comboBoxCategoryFSLI.Text = "Select Category";
            this.comboBoxCategoryFSLI.SelectedIndexChanged += new System.EventHandler(this.comboBoxCategoryFSLI_SelectedIndexChanged);
            // 
            // labelSelling
            // 
            this.labelSelling.AutoSize = true;
            this.labelSelling.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSelling.Location = new System.Drawing.Point(574, 9);
            this.labelSelling.Name = "labelSelling";
            this.labelSelling.Size = new System.Drawing.Size(168, 46);
            this.labelSelling.TabIndex = 11;
            this.labelSelling.Text = "Sellings";
            // 
            // dataGridViewNamePrice
            // 
            this.dataGridViewNamePrice.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewNamePrice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNamePrice.Location = new System.Drawing.Point(29, 423);
            this.dataGridViewNamePrice.Name = "dataGridViewNamePrice";
            this.dataGridViewNamePrice.RowHeadersWidth = 62;
            this.dataGridViewNamePrice.RowTemplate.Height = 28;
            this.dataGridViewNamePrice.Size = new System.Drawing.Size(321, 256);
            this.dataGridViewNamePrice.TabIndex = 9;
            this.dataGridViewNamePrice.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewNamePrice_CellClick);
            // 
            // textBoxQuantity
            // 
            this.textBoxQuantity.Location = new System.Drawing.Point(140, 135);
            this.textBoxQuantity.Name = "textBoxQuantity";
            this.textBoxQuantity.Size = new System.Drawing.Size(100, 26);
            this.textBoxQuantity.TabIndex = 7;
            this.textBoxQuantity.TextChanged += new System.EventHandler(this.textBoxQuantity_TextChanged);
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(140, 87);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(100, 26);
            this.textBoxPrice.TabIndex = 6;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(140, 41);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(100, 26);
            this.textBoxName.TabIndex = 5;
            // 
            // labelQuantityFSLI
            // 
            this.labelQuantityFSLI.AutoSize = true;
            this.labelQuantityFSLI.Location = new System.Drawing.Point(45, 135);
            this.labelQuantityFSLI.Name = "labelQuantityFSLI";
            this.labelQuantityFSLI.Size = new System.Drawing.Size(68, 20);
            this.labelQuantityFSLI.TabIndex = 3;
            this.labelQuantityFSLI.Text = "Quantity";
            // 
            // labelPriceFSLI
            // 
            this.labelPriceFSLI.AutoSize = true;
            this.labelPriceFSLI.Location = new System.Drawing.Point(45, 87);
            this.labelPriceFSLI.Name = "labelPriceFSLI";
            this.labelPriceFSLI.Size = new System.Drawing.Size(44, 20);
            this.labelPriceFSLI.TabIndex = 2;
            this.labelPriceFSLI.Text = "Price";
            // 
            // labelNameFSLI
            // 
            this.labelNameFSLI.AutoSize = true;
            this.labelNameFSLI.Location = new System.Drawing.Point(45, 41);
            this.labelNameFSLI.Name = "labelNameFSLI";
            this.labelNameFSLI.Size = new System.Drawing.Size(51, 20);
            this.labelNameFSLI.TabIndex = 1;
            this.labelNameFSLI.Text = "Name";
            // 
            // labelDateFSLI1
            // 
            this.labelDateFSLI1.AutoSize = true;
            this.labelDateFSLI1.Location = new System.Drawing.Point(45, 287);
            this.labelDateFSLI1.Name = "labelDateFSLI1";
            this.labelDateFSLI1.Size = new System.Drawing.Size(44, 20);
            this.labelDateFSLI1.TabIndex = 0;
            this.labelDateFSLI1.Text = "Date";
            // 
            // printDocumentSellings
            // 
            this.printDocumentSellings.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocumentSellings_PrintPage);
            // 
            // printPreviewDialogSelling
            // 
            this.printPreviewDialogSelling.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialogSelling.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialogSelling.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialogSelling.Enabled = true;
            this.printPreviewDialogSelling.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialogSelling.Icon")));
            this.printPreviewDialogSelling.Name = "printPreviewDialogSelling";
            this.printPreviewDialogSelling.Visible = false;
            // 
            // SellingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1189, 756);
            this.Controls.Add(this.panelSelling);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SellingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Selling";
            this.panelSelling.ResumeLayout(false);
            this.panelSelling.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSelling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNamePrice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSelling;
        private System.Windows.Forms.TextBox textBoxQuantity;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelQuantityFSLI;
        private System.Windows.Forms.Label labelPriceFSLI;
        private System.Windows.Forms.Label labelNameFSLI;
        private System.Windows.Forms.ComboBox comboBoxCategoryFSLI;
        private System.Windows.Forms.Label labelSelling;
        private System.Windows.Forms.DataGridView dataGridViewNamePrice;
        private System.Windows.Forms.Label labelDateFSLI2;
        private System.Windows.Forms.Button buttonXFromSelling;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DataGridView dataGridViewSelling;
        private System.Windows.Forms.Button buttonAddOrder;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label labelDateFSLI1;
        private System.Windows.Forms.TextBox textBoxTotal;
        private System.Windows.Forms.Label TotalFSLI;
        private System.Windows.Forms.Button buttonRefreshSelling;
        private System.Windows.Forms.TextBox textBoxRemains;
        private System.Windows.Forms.Label labelRemains;
        private System.Drawing.Printing.PrintDocument printDocumentSellings;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialogSelling;
        private System.Windows.Forms.Button buttonPrint;
    }
}