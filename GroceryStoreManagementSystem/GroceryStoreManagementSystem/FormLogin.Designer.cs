
namespace GroceryStoreManagementSystem
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            this.button_X = new System.Windows.Forms.Button();
            this.labelUserename = new System.Windows.Forms.Label();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.rectangleShapeLoginForm = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.labelWellcome = new System.Windows.Forms.Label();
            this.labelToOurStore = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelLogInFormDesign = new System.Windows.Forms.Label();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.buttonLogIn = new System.Windows.Forms.Button();
            this.checkBoxLoginPassword = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // button_X
            // 
            this.button_X.BackColor = System.Drawing.Color.Red;
            this.button_X.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_X.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_X.ForeColor = System.Drawing.Color.White;
            this.button_X.Location = new System.Drawing.Point(992, 25);
            this.button_X.Name = "button_X";
            this.button_X.Size = new System.Drawing.Size(51, 35);
            this.button_X.TabIndex = 0;
            this.button_X.Text = "X";
            this.button_X.UseVisualStyleBackColor = false;
            this.button_X.Click += new System.EventHandler(this.button_X_Click_1);
            // 
            // labelUserename
            // 
            this.labelUserename.AutoSize = true;
            this.labelUserename.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUserename.Location = new System.Drawing.Point(522, 167);
            this.labelUserename.Name = "labelUserename";
            this.labelUserename.Size = new System.Drawing.Size(153, 32);
            this.labelUserename.TabIndex = 1;
            this.labelUserename.Text = "Username:";
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.rectangleShapeLoginForm});
            this.shapeContainer1.Size = new System.Drawing.Size(1189, 756);
            this.shapeContainer1.TabIndex = 2;
            this.shapeContainer1.TabStop = false;
            // 
            // rectangleShapeLoginForm
            // 
            this.rectangleShapeLoginForm.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("rectangleShapeLoginForm.BackgroundImage")));
            this.rectangleShapeLoginForm.Location = new System.Drawing.Point(26, 108);
            this.rectangleShapeLoginForm.Name = "rectangleShapeLoginForm";
            this.rectangleShapeLoginForm.Size = new System.Drawing.Size(315, 318);
            // 
            // labelWellcome
            // 
            this.labelWellcome.AutoSize = true;
            this.labelWellcome.Font = new System.Drawing.Font("MV Boli", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWellcome.Location = new System.Drawing.Point(46, 25);
            this.labelWellcome.Name = "labelWellcome";
            this.labelWellcome.Size = new System.Drawing.Size(294, 95);
            this.labelWellcome.TabIndex = 3;
            this.labelWellcome.Text = "Grocery";
            // 
            // labelToOurStore
            // 
            this.labelToOurStore.AutoSize = true;
            this.labelToOurStore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelToOurStore.Location = new System.Drawing.Point(126, 107);
            this.labelToOurStore.Name = "labelToOurStore";
            this.labelToOurStore.Size = new System.Drawing.Size(71, 29);
            this.labelToOurStore.TabIndex = 4;
            this.labelToOurStore.Text = "Store";
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPassword.Location = new System.Drawing.Point(522, 269);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(147, 32);
            this.labelPassword.TabIndex = 5;
            this.labelPassword.Text = "Password:";
            // 
            // labelLogInFormDesign
            // 
            this.labelLogInFormDesign.AutoSize = true;
            this.labelLogInFormDesign.Font = new System.Drawing.Font("MV Boli", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLogInFormDesign.Location = new System.Drawing.Point(652, 66);
            this.labelLogInFormDesign.Name = "labelLogInFormDesign";
            this.labelLogInFormDesign.Size = new System.Drawing.Size(104, 37);
            this.labelLogInFormDesign.TabIndex = 6;
            this.labelLogInFormDesign.Text = "Log in";
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Location = new System.Drawing.Point(694, 174);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(282, 26);
            this.textBoxUsername.TabIndex = 7;
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Location = new System.Drawing.Point(694, 276);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(282, 26);
            this.textBoxPassword.TabIndex = 8;
            this.textBoxPassword.UseSystemPasswordChar = true;
            // 
            // buttonLogIn
            // 
            this.buttonLogIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonLogIn.Location = new System.Drawing.Point(659, 398);
            this.buttonLogIn.Name = "buttonLogIn";
            this.buttonLogIn.Size = new System.Drawing.Size(90, 45);
            this.buttonLogIn.TabIndex = 9;
            this.buttonLogIn.Text = "Log in";
            this.buttonLogIn.UseVisualStyleBackColor = true;
            this.buttonLogIn.Click += new System.EventHandler(this.buttonLogIn_Click);
            // 
            // checkBoxLoginPassword
            // 
            this.checkBoxLoginPassword.AutoSize = true;
            this.checkBoxLoginPassword.Location = new System.Drawing.Point(704, 334);
            this.checkBoxLoginPassword.Name = "checkBoxLoginPassword";
            this.checkBoxLoginPassword.Size = new System.Drawing.Size(148, 24);
            this.checkBoxLoginPassword.TabIndex = 11;
            this.checkBoxLoginPassword.Text = "Show Password";
            this.checkBoxLoginPassword.UseVisualStyleBackColor = true;
            this.checkBoxLoginPassword.CheckedChanged += new System.EventHandler(this.checkBoxLoginPassword_CheckedChanged_1);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Yellow;
            this.ClientSize = new System.Drawing.Size(1189, 756);
            this.Controls.Add(this.checkBoxLoginPassword);
            this.Controls.Add(this.buttonLogIn);
            this.Controls.Add(this.textBoxPassword);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.labelLogInFormDesign);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.labelToOurStore);
            this.Controls.Add(this.labelWellcome);
            this.Controls.Add(this.labelUserename);
            this.Controls.Add(this.button_X);
            this.Controls.Add(this.shapeContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_X;
        private System.Windows.Forms.Label labelUserename;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShapeLoginForm;
        private System.Windows.Forms.Label labelWellcome;
        private System.Windows.Forms.Label labelToOurStore;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelLogInFormDesign;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Button buttonLogIn;
        private System.Windows.Forms.CheckBox checkBoxLoginPassword;
    }
}

