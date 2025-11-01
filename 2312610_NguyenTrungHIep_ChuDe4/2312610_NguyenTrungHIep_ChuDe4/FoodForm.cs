using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _2312610_NguyenTrungHIep_ChuDe4
{
    public partial class FoodForm : Form
    {
        public FoodForm()
        {
            InitializeComponent();
        }

        string conn = "server=LAPTOP-470KBPRO; database=RestaurantManagement; Integrated Security = True";


        public void LoadFood(int categoryID)
        {
            SqlConnection connection = new SqlConnection(conn);
            SqlCommand sqlCommand = connection.CreateCommand();

            sqlCommand.CommandText = "SELECT Name FROM Category where ID = " + categoryID;

            connection.Open();

            string catName = sqlCommand.ExecuteScalar().ToString();
            this.Text = "Danh sách các món ăn thuộc nhóm: " + catName;

            sqlCommand.CommandText = "SELECT * FROM Food WHERE FoodCategoryID = " + categoryID;

            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);

            DataTable dt = new DataTable("Food");
            da.Fill(dt);

            dgvFood.DataSource = dt;

            connection.Close();
            connection.Dispose();
            da.Dispose();
        }

        public void ThemMoi()
        {
            SqlConnection connection = new SqlConnection(conn);

            foreach (DataGridViewRow row in dgvFood.SelectedRows)
            {
                
                    int id = Convert.ToInt32(row.Cells[0].Value);
                    string name = row.Cells[1].Value.ToString();
                    string unit = row.Cells[2].Value.ToString();
                    int foodCategoryID = Convert.ToInt32(row.Cells[3].Value);
                    int price = int.Parse(row.Cells[4].Value.ToString());
                    string notes = row.Cells[5].Value.ToString();

                    SqlCommand sqlCommand = connection.CreateCommand();

                    sqlCommand.CommandText = "exec Food_Insert " + id + ", N'" + name + "', N'" + unit + "', " + foodCategoryID + ", " + price + ", N'"+ notes + "'";

                    connection.Open();

                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);

                    DataTable dt = new DataTable("Food_Insert");
                    da.Fill(dt);

                    dgvFood.DataSource = dt;

                    connection.Close();
                    connection.Dispose();
                    da.Dispose();

                    LoadFood(foodCategoryID);
                
            }

        }

        public void CapNhat()
        {
            SqlConnection connection = new SqlConnection(conn);

            foreach (DataGridViewRow row in dgvFood.SelectedRows)
            {
                    int id = Convert.ToInt32(row.Cells[0].Value);
                    string name = row.Cells[1].Value.ToString();
                    string unit = row.Cells[2].Value.ToString();
                    float price = float.Parse(row.Cells[4].Value.ToString());
                    int foodCategoryID = Convert.ToInt32(row.Cells[3].Value);
                    string notes = row.Cells[5].Value.ToString();

                    SqlCommand sqlCommand = connection.CreateCommand();

                    sqlCommand.CommandText = "exec Food_Update " + id + ", N'" + name + "', N'" + unit + "', " + foodCategoryID + ", " + price + ", N'" + notes + "'";

                    connection.Open();

                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);

                    DataTable dt = new DataTable("Food_Update");
                    da.Fill(dt);

                    dgvFood.DataSource = dt;

                    connection.Close();
                    connection.Dispose();
                    da.Dispose();

                    LoadFood(foodCategoryID);

                
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvFood.SelectedRows)
            {
                if (row.Cells[0].Value == "0")
                {
                  MessageBox.Show("Vui lòng chọn món ăn để lưu!");
                    return;
                }
                int id = Convert.ToInt32(row.Cells[0].Value);
                if (id == 0)
                    {
                        ThemMoi();
                        MessageBox.Show("Thêm món thành công!");
                    }
                    else
                    {
                        CapNhat();
                        MessageBox.Show("Cập nhật món thành công!");
                    }

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(conn);

            string kq = MessageBox.Show("Bạn có chắc chắn muốn xóa món ăn này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString();
            if (kq == "Yes")
            {
                foreach (DataGridViewRow row in dgvFood.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        int id = Convert.ToInt32(row.Cells[0].Value);
                        SqlCommand cmd = connection.CreateCommand();
                        cmd.CommandText = "DELETE FROM Food WHERE ID=@id";
                        cmd.Parameters.AddWithValue("@id", id);
                        connection.Open();
                        int ec = cmd.ExecuteNonQuery();
                        if (ec == 1)
                        {
                            dgvFood.Rows.Remove(row);
                            MessageBox.Show("Xóa món ăn thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Xóa món ăn thất bại!");
                        }
                        connection.Close();
                    }
                }
            }
        }
    }
}
