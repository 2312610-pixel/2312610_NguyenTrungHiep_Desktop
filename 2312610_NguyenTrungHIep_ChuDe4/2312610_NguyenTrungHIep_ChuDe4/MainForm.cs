using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace _2312610_NguyenTrungHIep_ChuDe4
{
    public partial class MainForm : Form
    {
        string conn = "server=LAPTOP-470KBPRO; database=RestaurantManagement; Integrated Security = True";


        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBan();
        }
        private void LoadBan()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                string query = "SELECT * FROM Ban";
                SqlDataAdapter da = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                connection.Open();
                da.Fill(dt);
                connection.Close();
                connection.Dispose();
                dgvBan.DataSource = dt;
            }
        }
        // Thêm bàn mới

//                    foreach (DataGridViewRow row in dgvFood.SelectedRows)
//            {
//                if (row.Index == 0)
//                {
//                  MessageBox.Show("Vui lòng chọn món ăn để lưu!");
//                    return;
//                }
//                int id = Convert.ToInt32(row.Cells[0].Value);
//                if (id == 0)
//                    {
//                        ThemMoi();
//    MessageBox.Show("Thêm món thành công!");
//                    }
//                    else
//{
//    CapNhat();
//    MessageBox.Show("Cập nhật món thành công!");
//}

//            }


        public void ThemBan(string name, int status, int capacity)
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Ban_Insert", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Capacity", capacity);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        // Cập nhật bàn
        public void CapNhatBan(int id, string name, int status, int capacity)
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Ban_Update", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Capacity", capacity);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        // Xóa bàn
        public void XoaBan(int id)
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Ban_Delete", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        private void tsmiXoa_Click(object sender, EventArgs e)
        {
            if (dgvBan.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[0].Value);
                XoaBan(id);
                LoadBan();
            }

        }

        private void tsmiXemDM_Click(object sender, EventArgs e)
        {
            if (dgvBan.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[0].Value);
                // Hiển thị form danh mục hóa đơn cho bàn này
                BillsForm billsForm = new BillsForm(id);
                billsForm.ShowDialog();
            }

        }

        private void tsmiXemNK_Click(object sender, EventArgs e)
        {
            if (dgvBan.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[0].Value);
                // Hiển thị form nhật ký hóa đơn cho bàn này
                BillDetailsForm logForm = new BillDetailsForm(id);
                logForm.ShowDialog();
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int maBan = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[0].Value);
            string tenBan = dgvBan.SelectedRows[0].Cells[1].Value.ToString();
            int trangThai = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[2].Value);
            int soGhe = Convert.ToInt32(dgvBan.SelectedRows[0].Cells[3].Value);
            foreach (DataGridViewRow row in dgvBan.SelectedRows)
            {
                if (row.Index == 0)
                {
                    MessageBox.Show("Vui lòng chọn món ăn để lưu!");
                    return;
                }
                int id = Convert.ToInt32(row.Cells[0].Value);
                if (id == 0)
                {
                    ThemBan(tenBan, trangThai, soGhe);
                    MessageBox.Show("Thêm món thành công!");
                }
                else
                {
                    CapNhatBan(maBan, tenBan, trangThai, soGhe);
                    MessageBox.Show("Cập nhật món thành công!");
                }

            }

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadBan();
        }

        private void btnNhomMonAn_Click(object sender, EventArgs e)
        {
            var frm = new CategoryForm();
            frm.ShowDialog();
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            var frm = new BillsForm(0);
            frm.ShowDialog();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            var frm = new AccountManagerForm();
            frm.ShowDialog();
        }
    }
}
