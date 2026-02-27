namespace Registration
{
    partial class Form2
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
            groupBox2 = new GroupBox();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label6 = new Label();
            btnRegisterForm = new Button();
            label7 = new Label();
            btnLogInForm = new Button();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.InactiveBorder;
            groupBox2.Controls.Add(btnLogin);
            groupBox2.Controls.Add(txtPassword);
            groupBox2.Controls.Add(txtUsername);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(btnRegisterForm);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnLogInForm);
            groupBox2.Location = new Point(410, 120);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(547, 391);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Login";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Goldenrod;
            btnLogin.Location = new Point(106, 281);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(312, 45);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(193, 199);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(225, 27);
            txtPassword.TabIndex = 6;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(193, 151);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(225, 27);
            txtUsername.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(106, 206);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 4;
            label6.Text = "Password: ";
            // 
            // btnRegisterForm
            // 
            btnRegisterForm.BackColor = SystemColors.Control;
            btnRegisterForm.Location = new Point(267, 43);
            btnRegisterForm.Name = "btnRegisterForm";
            btnRegisterForm.Size = new Size(280, 45);
            btnRegisterForm.TabIndex = 3;
            btnRegisterForm.Text = "Register";
            btnRegisterForm.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(106, 154);
            label7.Name = "label7";
            label7.Size = new Size(82, 20);
            label7.TabIndex = 2;
            label7.Text = "Username: ";
            // 
            // btnLogInForm
            // 
            btnLogInForm.BackColor = Color.Goldenrod;
            btnLogInForm.Location = new Point(0, 43);
            btnLogInForm.Name = "btnLogInForm";
            btnLogInForm.Size = new Size(269, 45);
            btnLogInForm.TabIndex = 0;
            btnLogInForm.Text = "Log In";
            btnLogInForm.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(1364, 738);
            Controls.Add(groupBox2);
            Name = "Form2";
            Text = "Form2";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private Button btnLogin;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label6;
        private Button btnRegisterForm;
        private Label label7;
        private Button btnLogInForm;
    }
}