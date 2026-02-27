namespace Registration
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtConfirmPass = new TextBox();
            label5 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtUsername = new TextBox();
            label2 = new Label();
            btnRegister = new Button();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label3 = new Label();
            btnLoginForm = new Button();
            label6 = new Label();
            btnRegisterForm = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.InactiveBorder;
            groupBox1.Controls.Add(txtConfirmPass);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtUsername);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnRegister);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnLoginForm);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnRegisterForm);
            groupBox1.Location = new Point(402, 103);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(547, 509);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Register";
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Location = new Point(206, 343);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.Size = new Size(225, 27);
            txtConfirmPass.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(96, 350);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 12;
            label5.Text = "Confirm Pass: ";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(206, 292);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(225, 27);
            txtPassword.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(96, 299);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 10;
            label4.Text = "Password: ";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(206, 230);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(225, 27);
            txtUsername.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 237);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 8;
            label2.Text = "Username: ";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.CornflowerBlue;
            btnRegister.Location = new Point(96, 407);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(335, 45);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(206, 170);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(225, 27);
            txtLastName.TabIndex = 6;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(206, 120);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(225, 27);
            txtFirstName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(96, 177);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 4;
            label3.Text = "Last Name: ";
            // 
            // btnLoginForm
            // 
            btnLoginForm.BackColor = SystemColors.Control;
            btnLoginForm.Location = new Point(0, 26);
            btnLoginForm.Name = "btnLoginForm";
            btnLoginForm.Size = new Size(285, 45);
            btnLoginForm.TabIndex = 3;
            btnLoginForm.Text = "Log In";
            btnLoginForm.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(96, 123);
            label6.Name = "label6";
            label6.Size = new Size(87, 20);
            label6.TabIndex = 2;
            label6.Text = "First Name: ";
            // 
            // btnRegisterForm
            // 
            btnRegisterForm.BackColor = Color.CornflowerBlue;
            btnRegisterForm.Location = new Point(278, 26);
            btnRegisterForm.Name = "btnRegisterForm";
            btnRegisterForm.Size = new Size(269, 45);
            btnRegisterForm.TabIndex = 0;
            btnRegisterForm.Text = "Register";
            btnRegisterForm.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(1377, 712);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtConfirmPass;
        private Label label5;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtUsername;
        private Label label2;
        private Button btnRegister;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label3;
        private Button btnLoginForm;
        private Label label6;
        private Button btnRegisterForm;
    }
}
