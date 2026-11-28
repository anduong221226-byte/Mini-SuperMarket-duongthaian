namespace MiniSupermarket.WinForms
{
    // Form menu đơn giản (tạo bằng code) để mở 2 phân hệ quản lý
    public class FormMain : Form
    {
        public FormMain()
        {
            Text = "Mini Supermarket - Menu chính";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(360, 190);

            var btnCategory = new Button { Text = "Quản lý Nhóm hàng", Location = new Point(60, 35), Size = new Size(240, 45) };
            var btnCustomer = new Button { Text = "Quản lý Khách hàng", Location = new Point(60, 100), Size = new Size(240, 45) };

            btnCategory.Click += (s, e) => new FormCategoryManagement().Show();
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show();

            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);
        }
    }
}
