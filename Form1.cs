using System.Globalization;
using Dự_Án_1.Models;
using Microsoft.EntityFrameworkCore;

namespace Dự_Án_1
{

    public partial class Form1 : Form
    {
        QuanLyChiTieuContext db = new QuanLyChiTieuContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
            LoadDanhSach2();
        }
        private void LoadDanhSach()
        {
            var ListVT = db.ViTiens.Include(x => x.IdNguoiDungNavigation).ToList()
                .Select((s, Index) => new
                {
                    s.IdViTien,
                    s.IdNguoiDung,
                    s.Ten,
                    s.SoDu,
                    s.MoTa,

                }).ToList();
            dataGridView1.DataSource = ListVT;

            var listTH = db.NguoiDungs.ToList().Select(th => new
            {
                MaThuongHieu = (int?)th.IdNguoiDung,     // value thực dùng
                TenThuongHieu = th.IdNguoiDung.ToString() // hiển thị cũng là ID
            }).ToList();



            // Gán đúng field tên và giá trị
            comboBox1.DataSource = listTH;
            comboBox1.DisplayMember = "TenThuongHieu"; // Hiển thị: ID
            comboBox1.ValueMember = "MaThuongHieu";    // Giá trị khi chọn

        }

        private void ThemVT()
        {
            try
            {
                string tenVi = textBox2.Text.Trim();
                string moTa = textBox4.Text.Trim();
                decimal soDu = decimal.Parse(textBox3.Text);
                int idNguoiDung = Convert.ToInt32(comboBox1.SelectedValue);

                // Kiểm tra ví đã tồn tại (theo Tên + ID Người dùng)
                bool daTonTai = db.ViTiens.Any(v => v.Ten == tenVi && v.IdNguoiDung == idNguoiDung);
                if (daTonTai)
                {
                    MessageBox.Show("Ví tiền này đã tồn tại với người dùng được chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ViTien VT = new ViTien()
                {
                    Ten = tenVi,
                    SoDu = soDu,
                    MoTa = moTa,
                    IdNguoiDung = idNguoiDung
                };

                db.ViTiens.Add(VT);
                db.SaveChanges();

                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInput(); // Xoá nội dung input sau khi thêm
            }
            catch (FormatException)
            {
                MessageBox.Show("Số dư không đúng định dạng. Vui lòng nhập số hợp lệ.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Vui lòng chọn người dùng từ ComboBox.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm ví tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnThemViTien_Click(object sender, EventArgs e)
        {
            ThemVT();
            LoadDanhSach();
        }
        private void Xoa()
        {
            try
            {
                // Kiểm tra có dòng nào được chọn chưa
                if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells["IdViTien"].Value == null)
                {
                    MessageBox.Show("Vui lòng chọn một ví tiền để xoá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IdViTien"].Value);

                // Xác nhận trước khi xoá
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xoá ví tiền này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                var xoa = db.ViTiens.Find(id);
                if (xoa != null)
                {
                    db.ViTiens.Remove(xoa);
                    db.SaveChanges();
                    MessageBox.Show("Xoá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xoá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sua()
        {
            try
            {
                int id = (int)dataGridView1.CurrentRow.Cells["IdViTien"].Value;
                var sua = db.ViTiens.Find(id);
                if (sua == null) throw new Exception("Không tìm thấy ví cần sửa.");

                sua.Ten = textBox2.Text;
                sua.SoDu = decimal.Parse(textBox3.Text);
                sua.MoTa = textBox4.Text;
                sua.IdNguoiDung = (int?)comboBox1.SelectedValue;

                db.SaveChanges();
                MessageBox.Show("Sửa thành công");
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho Số Dư.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            Xoa();
            LoadDanhSach();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            sua();
            LoadDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = 0;
        }

        private void TimKiem()
        {
            string timkiem = textBox6.Text.Trim().ToLower();
            var ketQua = db.ViTiens
                .Include(s => s.IdNguoiDungNavigation)
                .ToList()
                .Where(s => s.Ten != null && s.Ten.ToLower().Contains(timkiem))
                .Select(s => new
                {
                    s.IdViTien,
                    s.IdNguoiDung,
                    s.Ten,
                    s.SoDu,
                    s.MoTa
                })
                .ToList();

            dataGridView1.DataSource = ketQua;
        }
        private void ClearInput()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TimKiem();
        }


















        private void LoadDanhSach2()
        {
            var ListGDDK = db.GiaoDichDinhKies.Include(s => s.IdDanhMucNavigation).Include(s => s.IdNguoiDungNavigation).ToList()
                .Select((s, Index) => new
                {
                    s.IdGd,
                    NguoiDung = s.IdNguoiDungNavigation.Ten,
                    DanhMuc = s.IdDanhMucNavigation.Ten,
                    s.SoTien,
                    s.Loai,
                    s.TanSuat,
                    s.NgayBatDau,
                    s.NgayKetThuc,
                    s.MoTa,
                }).ToList();
            dataGridView2.DataSource = ListGDDK;

            comboBox2.DataSource = db.NguoiDungs.ToList();
            comboBox2.DisplayMember = "Ten";
            comboBox2.ValueMember = "IdNguoiDung";

            comboBox3.DataSource = db.DanhMucThus.ToList();
            comboBox3.DisplayMember = "Ten";
            comboBox3.ValueMember = "IdDanhMucThu";

        }

        private void ThemGDDK()
        {
            try
            {
                int idNguoiDung = (int)comboBox2.SelectedValue;
                int idDanhMuc = (int)comboBox3.SelectedValue;
                decimal soTien = decimal.Parse(textBox7.Text);
                string loai = textBox8.Text.Trim();
                string tanSuat = textBox9.Text.Trim();
                DateOnly ngayBD = DateOnly.FromDateTime(dateTimePicker1.Value.Date);
                DateOnly ngayKT = DateOnly.FromDateTime(dateTimePicker2.Value.Date);
                string moTa = textBox10.Text.Trim();

                // ❗ Kiểm tra xem đã có bản ghi giống vậy chưa
                bool existed = db.GiaoDichDinhKies.Any(g =>
                    g.IdNguoiDung == idNguoiDung &&
                    g.IdDanhMuc == idDanhMuc &&
                    g.SoTien == soTien &&
                    g.Loai == loai &&
                    g.TanSuat == tanSuat &&
                    g.NgayBatDau == ngayBD &&
                    g.NgayKetThuc == ngayKT &&
                    g.MoTa == moTa
                );

                if (existed)
                {
                    MessageBox.Show("Giao dịch định kỳ này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Nếu không trùng thì thêm mới
                GiaoDichDinhKy DG = new GiaoDichDinhKy()
                {
                    IdNguoiDung = idNguoiDung,
                    IdDanhMuc = idDanhMuc,
                    SoTien = soTien,
                    Loai = loai,
                    TanSuat = tanSuat,
                    NgayBatDau = ngayBD,
                    NgayKetThuc = ngayKT,
                    MoTa = moTa
                };

                db.GiaoDichDinhKies.Add(DG);
                db.SaveChanges();
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }


        }

        private void btnThemGDDK_Click(object sender, EventArgs e)
        {
            ThemGDDK();
            LoadDanhSach2();
        }

        private void XoaGDDK()
        {
            try
            {
                // Kiểm tra có dòng nào đang được chọn chưa
                if (dataGridView2.CurrentRow == null || dataGridView2.CurrentRow.Cells["IdGd"].Value == null)
                {
                    MessageBox.Show("Vui lòng chọn một giao dịch định kỳ để xoá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["IdGd"].Value);

                // Xác nhận xoá
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xoá giao dịch định kỳ này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                var xoa = db.GiaoDichDinhKies.Find(id);
                if (xoa != null)
                {
                    db.GiaoDichDinhKies.Remove(xoa);
                    db.SaveChanges();
                    MessageBox.Show("Xoá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xoá giao dịch định kỳ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            XoaGDDK();
            LoadDanhSach2();
        }

        private void suaDGDK()
        {
            try
            {
                if (dataGridView2.CurrentRow == null || dataGridView2.CurrentRow.Cells["IdGd"].Value == null)
                {
                    MessageBox.Show("Vui lòng chọn một giao dịch định kỳ để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["IdGd"].Value);
                var sua = db.GiaoDichDinhKies.Find(id);
                if (sua == null) throw new Exception("Không tìm thấy giao dịch định kỳ.");

                sua.IdNguoiDung = (int?)comboBox2.SelectedValue;
                sua.IdDanhMuc = (int?)comboBox3.SelectedValue;
                sua.SoTien = decimal.Parse(textBox7.Text);
                sua.Loai = textBox8.Text.Trim();
                sua.TanSuat = textBox9.Text.Trim();
                sua.NgayBatDau = DateOnly.FromDateTime(dateTimePicker1.Value.Date);
                sua.NgayKetThuc = DateOnly.FromDateTime(dateTimePicker2.Value.Date);
                sua.MoTa = textBox10.Text.Trim();

                db.SaveChanges();
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Số tiền phải là số hợp lệ!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa giao dịch: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaDGDK_Click(object sender, EventArgs e)
        {
            suaDGDK();
            LoadDanhSach2();
        }

        private void LamMoiGDDK()
        {
            textBox5.Clear();
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LamMoiGDDK();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox5.Text = dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString();
            comboBox2.Text = dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString();
            comboBox3.Text = dataGridView2.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBox7.Text = dataGridView2.Rows[e.RowIndex].Cells[3].Value.ToString();
            textBox8.Text = dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString();
            textBox9.Text = dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString();

            // Ép kiểu DateOnly đúng cách
            DateOnly dateOnly1 = (DateOnly)dataGridView2.Rows[e.RowIndex].Cells[6].Value;
            dateTimePicker1.Value = dateOnly1.ToDateTime(TimeOnly.MinValue);

            DateOnly dateOnly2 = (DateOnly)dataGridView2.Rows[e.RowIndex].Cells[7].Value;
            dateTimePicker2.Value = dateOnly2.ToDateTime(TimeOnly.MinValue);

            textBox10.Text = dataGridView2.Rows[e.RowIndex].Cells[8].Value.ToString();
        }

        private void timkiemDGDK()
        {
            string timkiem = textBox11.Text.Trim().ToLower();

            var KetQua2 = db.GiaoDichDinhKies
                .Include(s => s.IdNguoiDungNavigation)
                .Include(s => s.IdDanhMucNavigation)
                .ToList() // Đưa toàn bộ dữ liệu vào bộ nhớ trước
                .Where(s =>
                    (s.IdNguoiDungNavigation.Ten != null && s.IdNguoiDungNavigation.Ten.ToLower().Contains(timkiem)) ||
                    (s.IdDanhMucNavigation.Ten != null && s.IdDanhMucNavigation.Ten.ToLower().Contains(timkiem)) ||
                    s.SoTien.ToString().ToLower().Contains(timkiem) ||
                    (s.Loai != null && s.Loai.ToLower().Contains(timkiem)) ||
                    (s.TanSuat != null && s.TanSuat.ToLower().Contains(timkiem)) ||
                    s.NgayBatDau.ToString("dd'/'MM'/'yyyy").Contains(timkiem) ||
                    s.NgayKetThuc.ToString("dd'/'MM'/'yyyy").Contains(timkiem) ||
                    (s.MoTa != null && s.MoTa.ToLower().Contains(timkiem))
                )
                .Select(s => new
                {
                    s.IdGd,
                    NguoiDung = s.IdNguoiDungNavigation.Ten,
                    DanhMuc = s.IdDanhMucNavigation.Ten,
                    s.SoTien,
                    s.Loai,
                    s.TanSuat,
                    NgayBatDau = s.NgayBatDau.ToString("dd'/'MM'/'yyyy"),
                    NgayKetThuc = s.NgayKetThuc.ToString("dd'/'MM'/'yyyy"),
                    s.MoTa,
                })
                .ToList();

            dataGridView2.DataSource = KetQua2;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
