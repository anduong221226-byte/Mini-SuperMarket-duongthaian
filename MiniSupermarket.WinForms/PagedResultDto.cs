namespace MiniSupermarket.WinForms
{
    // DTO hứng kết quả phân trang từ API
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    // Thanh phân trang (Trước / Trang x/y / Sau) tạo bằng code, thêm vào Form
    public class PagerBar
    {
        public Button BtnPrev { get; } = new Button { Text = "< Trước", Location = new Point(630, 12), Size = new Size(70, 32) };
        public Label LblPage { get; } = new Label { Text = "Trang 1/1", Location = new Point(705, 12), Size = new Size(100, 32), TextAlign = ContentAlignment.MiddleCenter };
        public Button BtnNext { get; } = new Button { Text = "Sau >", Location = new Point(810, 12), Size = new Size(70, 32) };

        public PagerBar(Form form, Func<Task> onPrev, Func<Task> onNext)
        {
            BtnPrev.Click += async (s, e) => await onPrev();
            BtnNext.Click += async (s, e) => await onNext();
            form.Controls.Add(BtnPrev);
            form.Controls.Add(LblPage);
            form.Controls.Add(BtnNext);
        }

        public void Update(int page, int totalPages, int totalCount)
        {
            LblPage.Text = $"Trang {page}/{totalPages} ({totalCount})";
            BtnPrev.Enabled = page > 1;
            BtnNext.Enabled = page < totalPages;
        }
    }
}
