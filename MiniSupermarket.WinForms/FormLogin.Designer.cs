namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(30, 30);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản:";
            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(30, 75);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu:";
            // txtUser
            txtUser.Location = new Point(120, 27);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(200, 27);
            txtUser.TabIndex = 0;
            // txtPass
            txtPass.Location = new Point(120, 72);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(200, 27);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;
            // btnLogin
            btnLogin.Location = new Point(120, 120);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(200, 36);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 185);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Mini Supermarket";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
    }
}
