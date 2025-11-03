using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1150080080_Nguyễn_Thanh_Tú_Bài_tập_tuần_9
{
    public partial class Thuchanh1 : Form
    {
        string strCon = "Host=localhost;Port=5432;Database=quanlybansach;Username=postgres;Password=Devilking147;";
        NpgsqlConnection sqlCon = null;

        public Thuchanh1()
        {
            InitializeComponent();
        }

        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new NpgsqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();

                string sql = @"SELECT ""ma_xb"", ""ten_xb"", ""dia_chi"" FROM ""nha_xuat_ban"";";
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, sqlCon);

                DataSet ds = new DataSet();
                adapter.Fill(ds, "tblNhaXuatBan");

                dgvDanhSach.DataSource = ds.Tables["tblNhaXuatBan"];

                DongKetNoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
