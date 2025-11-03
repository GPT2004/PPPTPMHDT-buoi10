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
    public partial class Thuchanh2 : Form
    {
        private readonly string connStr =
            "Host=localhost;Port=5432;Database=quanlybansach;Username=postgres;Password=Devilking147;";

        private NpgsqlConnection sqlCon = null;
        private NpgsqlDataAdapter adapter = null;
        private DataSet ds = null;

        public Thuchanh2()
        {
            InitializeComponent();
        }

        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new NpgsqlConnection(connStr);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        private void XoaDuLieuForm()
        {
            txtMaXB.Text = "";
            txtTenXB.Text = "";
            txtDiaChi.Text = "";
            txtMaXB.Focus();
        }

        private void HienThiDuLieu()
        {
            MoKetNoi();
            string query = @"SELECT ma_xb, ten_xb, dia_chi FROM ""nha_xuat_ban"" ORDER BY ma_xb;";

            adapter = new NpgsqlDataAdapter(query, sqlCon);
            var builder = new NpgsqlCommandBuilder(adapter);

            ds = new DataSet();
            adapter.Fill(ds, "tblNhaXuatBan");

            var tbl = ds.Tables["tblNhaXuatBan"];
            tbl.PrimaryKey = new DataColumn[] { tbl.Columns["ma_xb"] };

            dgvDanhSach.DataSource = tbl;
            DongKetNoi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                HienThiDuLieu();
                XoaDuLieuForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnThemDL_Click(object sender, EventArgs e)
        {
            try
            {
                if (ds == null) HienThiDuLieu();
                var tbl = ds.Tables["tblNhaXuatBan"];

                string ma = txtMaXB.Text.Trim();
                string ten = txtTenXB.Text.Trim();
                string diachi = txtDiaChi.Text.Trim();

                if (string.IsNullOrWhiteSpace(ma))
                {
                    MessageBox.Show("Vui lòng nhập Mã NXB!");
                    txtMaXB.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(ten))
                {
                    MessageBox.Show("Vui lòng nhập Tên NXB!");
                    txtTenXB.Focus();
                    return;
                }

                if (tbl.Rows.Find(ma) != null)
                {
                    MessageBox.Show("Mã NXB đã tồn tại!");
                    txtMaXB.Focus();
                    return;
                }

                DataRow row = tbl.NewRow();
                row["ma_xb"] = ma;
                row["ten_xb"] = ten;
                row["dia_chi"] = string.IsNullOrWhiteSpace(diachi) ? (object)DBNull.Value : diachi;
                tbl.Rows.Add(row);

                int kq = adapter.Update(tbl);
                if (kq > 0)
                {
                    MessageBox.Show("✅ Thêm dữ liệu thành công!");
                    HienThiDuLieu();
                    XoaDuLieuForm();
                }
                else
                {
                    MessageBox.Show("❌ Thêm dữ liệu không thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message);
            }
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
