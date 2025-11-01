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

namespace Lab_Advanced_Command
{
    public partial class frmAccount : Form
    {
        string connectionString = Configs.ConnectionString;

        public frmAccount()
        {
            InitializeComponent();
        }

        private void frmAccount_Load(object sender, EventArgs e)
        {
            LoadAccount();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddAccount addAccount = new frmAddAccount();
            addAccount.ShowDialog();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadAccount()
        {
            SqlConnection con = new SqlConnection(connectionString);
            
                SqlCommand cmd = con.CreateCommand();

                cmd.CommandText = "select AccountName, FullName, Email, Tell, DateCreated from Account";

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();

                con.Open();

                adapter.Fill(table);

                con.Close();
                con.Dispose();

                dgvAccount.DataSource = table;
            
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedrow = dgvAccount.SelectedRows[0];
                DataRowView rowview = selectedrow.DataBoundItem as DataRowView;

                frmAddAccount accountForm = new frmAddAccount();
                accountForm.Show(this);
                accountForm.DisplayAccount(rowview);
            }

        }

        private void stmDanhSach_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvAccount.SelectedRows[0];
                DataRowView rowview = selectedRow.DataBoundItem as DataRowView;

                ListRole listrole = new ListRole();
                listrole.Show(this);
                //Lấy dữ liệu từ dòng được chọn
                listrole.DisplayRole(rowview);
            }

        }

        private void tsmNhatKy_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedrow = dgvAccount.SelectedRows[0];
                DataRowView rowview = selectedrow.DataBoundItem as DataRowView;

                frmBill billForm = new frmBill();
                billForm.Show(this);
                billForm.DisplayBill(rowview);
            }

        }
    }
}
