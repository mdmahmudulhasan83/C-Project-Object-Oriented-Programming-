
namespace GroceryStoreManagementSystem
{
    partial class Product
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
            this.buttonSellerFP = new System.Windows.Forms.Button();
            this.buttonCategoryFP = new System.Windows.Forms.Button();
            this.buttonSellingFP = new System.Windows.Forms.Button();
            this.buttonAddFP = new System.Windows.Forms.Button();
            this.buttonXProductForm = new System.Windows.Forms.Button();
            this.buttonUpdateFP = new System.Windows.Forms.Button();
            this.panelProduct = new System.Windows.Forms.Panel();
            this.comboBoxCategoryFP = new System.Windows.Forms.ComboBox();
            this.labelManageProduct = new System.Windows.Forms.Label();
            this.buttonViewFP = new System.Windows.Forms.Button();
            this.buttonDeleteFP = new System.Windows.Forms.Button();
            this.dataGridViewProduct = new System.Windows.Forms.DataGridView();
            this.textBoxQuantityFP = new System.Windows.Forms.TextBox();
            this.textBoxPriceFP = new System.Windows.Forms.TextBox();
            this.textBoxNameFP = new System.Windows.Forms.TextBox();
            this.textBoxIDFP = new System.Windows.Forms.TextBox();
            this.labelCategoryFP = new System.Windows.Forms.Label();
            this.labelQuantityFP = new System.Windows.Forms.Label();
            this.labelPriceFP = new System.Windows.Forms.Label();
            this.labelNameFP = new System.Windows.Forms.Label();
            this.labelIDFP = new System.Windows.Forms.Label();
            this.panelProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonSellerFP
            // 
            this.buttonSellerFP.Location = new System.Drawing.Point(36, 109);
            this.buttonSellerFP.Name = "buttonSellerFP";
            this.buttonSellerFP.Size = new System.Drawing.Size(75, 37);
            this.buttonSellerFP.TabIndex = 0;
            this.buttonSellerFP.Text = "Seller";
            this.buttonSellerFP.UseVisualStyleBackColor = true;
            this.buttonSellerFP.Click += new System.EventHandler(this.buttonSellerFP_Click_1);
            // 
            // buttonCategoryFP
            // 
            this.buttonCategoryFP.Location = new System.Drawing.Point(36, 198);
            this.buttonCategoryFP.Name = "buttonCategoryFP";
            this.buttonCategoryFP.Size = new System.Drawing.Size(75, 34);
            this.buttonCategoryFP.TabIndex = 1;
            this.buttonCategoryFP.Text = "Category";
            this.buttonCategoryFP.UseVisualStyleBackColor = true;
            this.buttonCategoryFP.Click += new System.EventHandler(this.buttonCategoryFP_Click_1);
            // 
            // buttonSellingFP
            // 
            this.buttonSellingFP.Location = new System.Drawing.Point(36, 282);
            this.buttonSellingFP.Name = "buttonSellingFP";
            this.buttonSellingFP.Size = new System.Drawing.Size(75, 36);
            this.buttonSellingFP.TabIndex = 2;
            this.buttonSellingFP.Text = "Selling";
            this.buttonSellingFP.UseVisualStyleBackColor = true;
            this.buttonSellingFP.Click += new System.EventHandler(this.buttonSellingFP_Click_1);
            // 
            // buttonAddFP
            // 
            this.buttonAddFP.Location = new System.Drawing.Point(13, 477);
            this.buttonAddFP.Name = "buttonAddFP";
            this.buttonAddFP.Size = new System.Drawing.Size(75, 34);
            this.buttonAddFP.TabIndex = 3;
            this.buttonAddFP.Text = "Add";
            this.buttonAddFP.UseVisualStyleBackColor = true;
            this.buttonAddFP.Click += new System.EventHandler(this.buttonAddFP_Click);
            // 
            // buttonXProductForm
            // 
            this.buttonXProductForm.BackColor = System.Drawing.Color.Red;
            this.buttonXProductForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonXProductForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXProductForm.Location = new System.Drawing.Point(1105, 12);
            this.buttonXProductForm.Name = "buttonXProductForm";
            this.buttonXProductForm.Size = new System.Drawing.Size(55, 32);
            this.buttonXProductForm.TabIndex = 4;
            this.buttonXProductForm.Text = "X";
            this.buttonXProductForm.UseVisualStyleBackColor = false;
            this.buttonXProductForm.Click += new System.EventHandler(this.buttonXProductForm_Click);
            // 
            // buttonUpdateFP
            // 
            this.buttonUpdateFP.Location = new System.Drawing.Point(107, 477);
            this.buttonUpdateFP.Name = "buttonUpdateFP";
            this.buttonUpdateFP.Size = new System.Drawing.Size(75, 34);
            this.buttonUpdateFP.TabIndex = 5;
            this.buttonUpdateFP.Text = "Update";
            this.buttonUpdateFP.UseVisualStyleBackColor = true;
            this.buttonUpdateFP.Click += new System.EventHandler(this.buttonUpdateFP_Click);
            // 
            // panelProduct
            // 
            this.panelProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panelProduct.Controls.Add(this.comboBoxCategoryFP);
            this.panelProduct.Controls.Add(this.labelManageProduct);
            this.panelProduct.Controls.Add(this.buttonViewFP);
            this.panelProduct.Controls.Add(this.buttonDeleteFP);
            this.panelProduct.Controls.Add(this.dataGridViewProduct);
            this.panelProduct.Controls.Add(this.buttonUpdateFP);
            this.panelProduct.Controls.Add(this.buttonAddFP);
            this.panelProduct.Controls.Add(this.textBoxQuantityFP);
            this.panelProduct.Controls.Add(this.textBoxPriceFP);
            this.panelProduct.Controls.Add(this.textBoxNameFP);
            this.panelProduct.Controls.Add(this.textBoxIDFP);
            this.panelProduct.Controls.Add(this.labelCategoryFP);
            this.panelProduct.Controls.Add(this.labelQuantityFP);
            this.panelProduct.Controls.Add(this.labelPriceFP);
            this.panelProduct.Controls.Add(this.labelNameFP);
            this.panelProduct.Controls.Add(this.labelIDFP);
            this.panelProduct.Location = new System.Drawing.Point(184, 50);
            this.panelProduct.Name = "panelProduct";
            this.panelProduct.Size = new System.Drawing.Size(976, 673);
            this.panelProduct.TabIndex = 6;
            // 
            // comboBoxCategoryFP
            // 
            this.comboBoxCategoryFP.FormattingEnabled = true;
            this.comboBoxCategoryFP.Items.AddRange(new object[] {
            "Fruit",
            "Juice",
            "Meat ",
            "Frozen Food",
            "Bread",
            "Sea food",
            "Soups"});
            this.comboBoxCategoryFP.Location = new System.Drawing.Point(140, 330);
            this.comboBoxCategoryFP.Name = "comboBoxCategoryFP";
            this.comboBoxCategoryFP.Size = new System.Drawing.Size(121, 28);
            this.comboBoxCategoryFP.TabIndex = 14;
            // 
            // labelManageProduct
            // 
            this.labelManageProduct.AutoSize = true;
            this.labelManageProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelManageProduct.Location = new System.Drawing.Point(390, 0);
            this.labelManageProduct.Name = "labelManageProduct";
            this.labelManageProduct.Size = new System.Drawing.Size(348, 46);
            this.labelManageProduct.TabIndex = 13;
            this.labelManageProduct.Text = "Manage Products";
            // 
            // buttonViewFP
            // 
            this.buttonViewFP.Location = new System.Drawing.Point(309, 628);
            this.buttonViewFP.Name = "buttonViewFP";
            this.buttonViewFP.Size = new System.Drawing.Size(75, 34);
            this.buttonViewFP.TabIndex = 7;
            this.buttonViewFP.Text = "View";
            this.buttonViewFP.UseVisualStyleBackColor = true;
            this.buttonViewFP.Click += new System.EventHandler(this.buttonViewFP_Click);
            // 
            // buttonDeleteFP
            // 
            this.buttonDeleteFP.Location = new System.Drawing.Point(208, 477);
            this.buttonDeleteFP.Name = "buttonDeleteFP";
            this.buttonDeleteFP.Size = new System.Drawing.Size(75, 34);
            this.buttonDeleteFP.TabIndex = 12;
            this.buttonDeleteFP.Text = "Delete";
            this.buttonDeleteFP.UseVisualStyleBackColor = true;
            this.buttonDeleteFP.Click += new System.EventHandler(this.buttonDeleteFP_Click);
            // 
            // dataGridViewProduct
            // 
            this.dataGridViewProduct.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.dataGridViewProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProduct.Location = new System.Drawing.Point(309, 73);
            this.dataGridViewProduct.Name = "dataGridViewProduct";
            this.dataGridViewProduct.RowHeadersWidth = 62;
            this.dataGridViewProduct.RowTemplate.Height = 28;
            this.dataGridViewProduct.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProduct.Size = new System.Drawing.Size(646, 549);
            this.dataGridViewProduct.TabIndex = 11;
            this.dataGridViewProduct.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewProduct_CellClick);
            // 
            // textBoxQuantityFP
            // 
            this.textBoxQuantityFP.Location = new System.Drawing.Point(140, 189);
            this.textBoxQuantityFP.Name = "textBoxQuantityFP";
            this.textBoxQuantityFP.Size = new System.Drawing.Size(121, 26);
            this.textBoxQuantityFP.TabIndex = 9;
            // 
            // textBoxPriceFP
            // 
            this.textBoxPriceFP.Location = new System.Drawing.Point(140, 263);
            this.textBoxPriceFP.Name = "textBoxPriceFP";
            this.textBoxPriceFP.Size = new System.Drawing.Size(121, 26);
            this.textBoxPriceFP.TabIndex = 8;
            // 
            // textBoxNameFP
            // 
            this.textBoxNameFP.Location = new System.Drawing.Point(140, 132);
            this.textBoxNameFP.Name = "textBoxNameFP";
            this.textBoxNameFP.Size = new System.Drawing.Size(121, 26);
            this.textBoxNameFP.TabIndex = 7;
            // 
            // textBoxIDFP
            // 
            this.textBoxIDFP.Location = new System.Drawing.Point(140, 73);
            this.textBoxIDFP.Name = "textBoxIDFP";
            this.textBoxIDFP.Size = new System.Drawing.Size(121, 26);
            this.textBoxIDFP.TabIndex = 6;
            // 
            // labelCategoryFP
            // 
            this.labelCategoryFP.AutoSize = true;
            this.labelCategoryFP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCategoryFP.Location = new System.Drawing.Point(40, 330);
            this.labelCategoryFP.Name = "labelCategoryFP";
            this.labelCategoryFP.Size = new System.Drawing.Size(73, 20);
            this.labelCategoryFP.TabIndex = 4;
            this.labelCategoryFP.Text = "Category";
            // 
            // labelQuantityFP
            // 
            this.labelQuantityFP.AutoSize = true;
            this.labelQuantityFP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuantityFP.Location = new System.Drawing.Point(40, 189);
            this.labelQuantityFP.Name = "labelQuantityFP";
            this.labelQuantityFP.Size = new System.Drawing.Size(68, 20);
            this.labelQuantityFP.TabIndex = 3;
            this.labelQuantityFP.Text = "Quantity";
            // 
            // labelPriceFP
            // 
            this.labelPriceFP.AutoSize = true;
            this.labelPriceFP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPriceFP.Location = new System.Drawing.Point(40, 263);
            this.labelPriceFP.Name = "labelPriceFP";
            this.labelPriceFP.Size = new System.Drawing.Size(44, 20);
            this.labelPriceFP.TabIndex = 2;
            this.labelPriceFP.Text = "Price";
            // 
            // labelNameFP
            // 
            this.labelNameFP.AutoSize = true;
            this.labelNameFP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNameFP.Location = new System.Drawing.Point(46, 135);
            this.labelNameFP.Name = "labelNameFP";
            this.labelNameFP.Size = new System.Drawing.Size(51, 20);
            this.labelNameFP.TabIndex = 1;
            this.labelNameFP.Text = "Name";
            // 
            // labelIDFP
            // 
            this.labelIDFP.AutoSize = true;
            this.labelIDFP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIDFP.Location = new System.Drawing.Point(46, 76);
            this.labelIDFP.Name = "labelIDFP";
            this.labelIDFP.Size = new System.Drawing.Size(26, 20);
            this.labelIDFP.TabIndex = 0;
            this.labelIDFP.Text = "ID";
            // 
            // Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1189, 756);
            this.Controls.Add(this.panelProduct);
            this.Controls.Add(this.buttonXProductForm);
            this.Controls.Add(this.buttonSellingFP);
            this.Controls.Add(this.buttonCategoryFP);
            this.Controls.Add(this.buttonSellerFP);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product";
            this.panelProduct.ResumeLayout(false);
            this.panelProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonSellerFP;
        private System.Windows.Forms.Button buttonCategoryFP;
        private System.Windows.Forms.Button buttonSellingFP;
        private System.Windows.Forms.Button buttonAddFP;
        private System.Windows.Forms.Button buttonXProductForm;
        private System.Windows.Forms.Button buttonUpdateFP;
        private System.Windows.Forms.Panel panelProduct;
        private System.Windows.Forms.Label labelManageProduct;
        private System.Windows.Forms.Button buttonDeleteFP;
        private System.Windows.Forms.DataGridView dataGridViewProduct;
        private System.Windows.Forms.TextBox textBoxQuantityFP;
        private System.Windows.Forms.TextBox textBoxPriceFP;
        private System.Windows.Forms.TextBox textBoxNameFP;
        private System.Windows.Forms.TextBox textBoxIDFP;
        private System.Windows.Forms.Label labelCategoryFP;
        private System.Windows.Forms.Label labelQuantityFP;
        private System.Windows.Forms.Label labelPriceFP;
        private System.Windows.Forms.Label labelNameFP;
        private System.Windows.Forms.Label labelIDFP;
        private System.Windows.Forms.Button buttonViewFP;
        private System.Windows.Forms.ComboBox comboBoxCategoryFP;
    }
}