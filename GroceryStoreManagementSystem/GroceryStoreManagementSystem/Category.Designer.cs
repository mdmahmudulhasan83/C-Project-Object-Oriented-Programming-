
namespace GroceryStoreManagementSystem
{
    partial class Category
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
            this.buttonSellerFC = new System.Windows.Forms.Button();
            this.buttonProductFC = new System.Windows.Forms.Button();
            this.buttonSellingFC = new System.Windows.Forms.Button();
            this.panelCategories = new System.Windows.Forms.Panel();
            this.buttonViewFC = new System.Windows.Forms.Button();
            this.dataGridViewFC = new System.Windows.Forms.DataGridView();
            this.buttonDeleteFC = new System.Windows.Forms.Button();
            this.buttonUpdateFC = new System.Windows.Forms.Button();
            this.buttonAddFC = new System.Windows.Forms.Button();
            this.textBoxDescriptionFC = new System.Windows.Forms.TextBox();
            this.textBoxNameFC = new System.Windows.Forms.TextBox();
            this.textBoxIDFC = new System.Windows.Forms.TextBox();
            this.labelManageCatagories = new System.Windows.Forms.Label();
            this.labelDescriptionFC = new System.Windows.Forms.Label();
            this.labelNameFC = new System.Windows.Forms.Label();
            this.labelIDFC = new System.Windows.Forms.Label();
            this.buttonXCategoryForm = new System.Windows.Forms.Button();
            this.panelCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFC)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonSellerFC
            // 
            this.buttonSellerFC.Location = new System.Drawing.Point(12, 106);
            this.buttonSellerFC.Name = "buttonSellerFC";
            this.buttonSellerFC.Size = new System.Drawing.Size(75, 32);
            this.buttonSellerFC.TabIndex = 0;
            this.buttonSellerFC.Text = "Seller";
            this.buttonSellerFC.UseVisualStyleBackColor = true;
            this.buttonSellerFC.Click += new System.EventHandler(this.buttonSellerFC_Click_1);
            // 
            // buttonProductFC
            // 
            this.buttonProductFC.Location = new System.Drawing.Point(12, 187);
            this.buttonProductFC.Name = "buttonProductFC";
            this.buttonProductFC.Size = new System.Drawing.Size(75, 39);
            this.buttonProductFC.TabIndex = 1;
            this.buttonProductFC.Text = "Product";
            this.buttonProductFC.UseVisualStyleBackColor = true;
            this.buttonProductFC.Click += new System.EventHandler(this.buttonProductFC_Click_1);
            // 
            // buttonSellingFC
            // 
            this.buttonSellingFC.Location = new System.Drawing.Point(12, 268);
            this.buttonSellingFC.Name = "buttonSellingFC";
            this.buttonSellingFC.Size = new System.Drawing.Size(75, 34);
            this.buttonSellingFC.TabIndex = 2;
            this.buttonSellingFC.Text = "Selling";
            this.buttonSellingFC.UseVisualStyleBackColor = true;
            this.buttonSellingFC.Click += new System.EventHandler(this.buttonSellingFC_Click_1);
            // 
            // panelCategories
            // 
            this.panelCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panelCategories.Controls.Add(this.buttonViewFC);
            this.panelCategories.Controls.Add(this.dataGridViewFC);
            this.panelCategories.Controls.Add(this.buttonDeleteFC);
            this.panelCategories.Controls.Add(this.buttonUpdateFC);
            this.panelCategories.Controls.Add(this.buttonAddFC);
            this.panelCategories.Controls.Add(this.textBoxDescriptionFC);
            this.panelCategories.Controls.Add(this.textBoxNameFC);
            this.panelCategories.Controls.Add(this.textBoxIDFC);
            this.panelCategories.Controls.Add(this.labelManageCatagories);
            this.panelCategories.Controls.Add(this.labelDescriptionFC);
            this.panelCategories.Controls.Add(this.labelNameFC);
            this.panelCategories.Controls.Add(this.labelIDFC);
            this.panelCategories.Location = new System.Drawing.Point(117, 55);
            this.panelCategories.Name = "panelCategories";
            this.panelCategories.Size = new System.Drawing.Size(1034, 676);
            this.panelCategories.TabIndex = 3;
            // 
            // buttonViewFC
            // 
            this.buttonViewFC.Location = new System.Drawing.Point(279, 638);
            this.buttonViewFC.Name = "buttonViewFC";
            this.buttonViewFC.Size = new System.Drawing.Size(75, 35);
            this.buttonViewFC.TabIndex = 12;
            this.buttonViewFC.Text = "View";
            this.buttonViewFC.UseVisualStyleBackColor = true;
            this.buttonViewFC.Click += new System.EventHandler(this.buttonViewFC_Click_1);
            // 
            // dataGridViewFC
            // 
            this.dataGridViewFC.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.dataGridViewFC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFC.Location = new System.Drawing.Point(279, 62);
            this.dataGridViewFC.Name = "dataGridViewFC";
            this.dataGridViewFC.RowHeadersWidth = 62;
            this.dataGridViewFC.RowTemplate.Height = 28;
            this.dataGridViewFC.Size = new System.Drawing.Size(732, 570);
            this.dataGridViewFC.TabIndex = 11;
            this.dataGridViewFC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewFC_CellClick);
            // 
            // buttonDeleteFC
            // 
            this.buttonDeleteFC.Location = new System.Drawing.Point(187, 457);
            this.buttonDeleteFC.Name = "buttonDeleteFC";
            this.buttonDeleteFC.Size = new System.Drawing.Size(75, 40);
            this.buttonDeleteFC.TabIndex = 9;
            this.buttonDeleteFC.Text = "Delete";
            this.buttonDeleteFC.UseVisualStyleBackColor = true;
            this.buttonDeleteFC.Click += new System.EventHandler(this.buttonDeleteFC_Click_1);
            // 
            // buttonUpdateFC
            // 
            this.buttonUpdateFC.Location = new System.Drawing.Point(95, 457);
            this.buttonUpdateFC.Name = "buttonUpdateFC";
            this.buttonUpdateFC.Size = new System.Drawing.Size(75, 35);
            this.buttonUpdateFC.TabIndex = 8;
            this.buttonUpdateFC.Text = "Update";
            this.buttonUpdateFC.UseVisualStyleBackColor = true;
            this.buttonUpdateFC.Click += new System.EventHandler(this.buttonUpdateFC_Click_1);
            // 
            // buttonAddFC
            // 
            this.buttonAddFC.Location = new System.Drawing.Point(3, 457);
            this.buttonAddFC.Name = "buttonAddFC";
            this.buttonAddFC.Size = new System.Drawing.Size(75, 33);
            this.buttonAddFC.TabIndex = 7;
            this.buttonAddFC.Text = "Add";
            this.buttonAddFC.UseVisualStyleBackColor = true;
            this.buttonAddFC.Click += new System.EventHandler(this.buttonAddFC_Click_1);
            // 
            // textBoxDescriptionFC
            // 
            this.textBoxDescriptionFC.Location = new System.Drawing.Point(162, 245);
            this.textBoxDescriptionFC.Name = "textBoxDescriptionFC";
            this.textBoxDescriptionFC.Size = new System.Drawing.Size(100, 26);
            this.textBoxDescriptionFC.TabIndex = 6;
            // 
            // textBoxNameFC
            // 
            this.textBoxNameFC.Location = new System.Drawing.Point(162, 169);
            this.textBoxNameFC.Name = "textBoxNameFC";
            this.textBoxNameFC.Size = new System.Drawing.Size(100, 26);
            this.textBoxNameFC.TabIndex = 5;
            // 
            // textBoxIDFC
            // 
            this.textBoxIDFC.Location = new System.Drawing.Point(162, 110);
            this.textBoxIDFC.Name = "textBoxIDFC";
            this.textBoxIDFC.Size = new System.Drawing.Size(100, 26);
            this.textBoxIDFC.TabIndex = 4;
            // 
            // labelManageCatagories
            // 
            this.labelManageCatagories.AutoSize = true;
            this.labelManageCatagories.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelManageCatagories.Location = new System.Drawing.Point(458, 0);
            this.labelManageCatagories.Name = "labelManageCatagories";
            this.labelManageCatagories.Size = new System.Drawing.Size(384, 46);
            this.labelManageCatagories.TabIndex = 3;
            this.labelManageCatagories.Text = "Manage Catagories";
            // 
            // labelDescriptionFC
            // 
            this.labelDescriptionFC.AutoSize = true;
            this.labelDescriptionFC.Location = new System.Drawing.Point(38, 245);
            this.labelDescriptionFC.Name = "labelDescriptionFC";
            this.labelDescriptionFC.Size = new System.Drawing.Size(89, 20);
            this.labelDescriptionFC.TabIndex = 2;
            this.labelDescriptionFC.Text = "Description";
            // 
            // labelNameFC
            // 
            this.labelNameFC.AutoSize = true;
            this.labelNameFC.Location = new System.Drawing.Point(38, 169);
            this.labelNameFC.Name = "labelNameFC";
            this.labelNameFC.Size = new System.Drawing.Size(51, 20);
            this.labelNameFC.TabIndex = 1;
            this.labelNameFC.Text = "Name";
            // 
            // labelIDFC
            // 
            this.labelIDFC.AutoSize = true;
            this.labelIDFC.Location = new System.Drawing.Point(38, 110);
            this.labelIDFC.Name = "labelIDFC";
            this.labelIDFC.Size = new System.Drawing.Size(26, 20);
            this.labelIDFC.TabIndex = 0;
            this.labelIDFC.Text = "ID";
            // 
            // buttonXCategoryForm
            // 
            this.buttonXCategoryForm.BackColor = System.Drawing.Color.Red;
            this.buttonXCategoryForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonXCategoryForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXCategoryForm.Location = new System.Drawing.Point(1115, 12);
            this.buttonXCategoryForm.Name = "buttonXCategoryForm";
            this.buttonXCategoryForm.Size = new System.Drawing.Size(49, 37);
            this.buttonXCategoryForm.TabIndex = 10;
            this.buttonXCategoryForm.Text = "X";
            this.buttonXCategoryForm.UseVisualStyleBackColor = false;
            this.buttonXCategoryForm.Click += new System.EventHandler(this.buttonXCategoryForm_Click);
            // 
            // Category
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1189, 756);
            this.Controls.Add(this.panelCategories);
            this.Controls.Add(this.buttonXCategoryForm);
            this.Controls.Add(this.buttonSellingFC);
            this.Controls.Add(this.buttonProductFC);
            this.Controls.Add(this.buttonSellerFC);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Category";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Category";
            this.panelCategories.ResumeLayout(false);
            this.panelCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFC)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonSellerFC;
        private System.Windows.Forms.Button buttonProductFC;
        private System.Windows.Forms.Button buttonSellingFC;
        private System.Windows.Forms.Panel panelCategories;
        private System.Windows.Forms.DataGridView dataGridViewFC;
        private System.Windows.Forms.Button buttonXCategoryForm;
        private System.Windows.Forms.Button buttonDeleteFC;
        private System.Windows.Forms.Button buttonUpdateFC;
        private System.Windows.Forms.Button buttonAddFC;
        private System.Windows.Forms.TextBox textBoxDescriptionFC;
        private System.Windows.Forms.TextBox textBoxNameFC;
        private System.Windows.Forms.TextBox textBoxIDFC;
        private System.Windows.Forms.Label labelManageCatagories;
        private System.Windows.Forms.Label labelDescriptionFC;
        private System.Windows.Forms.Label labelNameFC;
        private System.Windows.Forms.Label labelIDFC;
        private System.Windows.Forms.Button buttonViewFC;
    }
}