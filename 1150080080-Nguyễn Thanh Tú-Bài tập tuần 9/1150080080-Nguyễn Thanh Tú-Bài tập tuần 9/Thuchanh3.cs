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
    public partial class Thuchanh3 : Form
    {
       
        private readonly string connStr =
            "Host=localhost;Port=5432;Database=quanlybansach;Username=postgres;Password=Devilking147;";

        private NpgsqlConnection _conn = null;
        private NpgsqlDataAdapter _adapter = null;
        private DataSet _ds = null;
        private int _vt = -1;   

        public Thuchanh3()
        {
            InitializeComponent();
        }

        private void MoKetNoi()
        {
            if (_conn == null) _conn = new NpgsqlConnection(connStr);
            if (_conn.State == ConnectionState.Closed) _conn.Open();
        }

        private void DongKetNoi()
        {
            if (_conn != null && _conn.State == ConnectionState.Open) _conn.Close();
        }

        private void XoaDuLieuForm()
        {
            txtMaXB.Text = "";       
            txtTenXB.Text = "";
            txtDiaChi.Text = "";
            _vt = -1;
        }

        private void HienThiDuLieu()
        {
            MoKetNoi();

            string sql = @"SELECT ma_xb, ten_xb, dia_chi FROM ""nha_xuat_ban"" ORDER BY ma_xb;";
            _adapter = new NpgsqlDataAdapter(sql, _conn);

            var builder = new NpgsqlCommandBuilder(_adapter);

            _ds = new DataSet();
            _adapter.Fill(_ds, "tblNhaXuatBan");

            var tbl = _ds.Tables["tblNhaXuatBan"];
            tbl.PrimaryKey = new DataColumn[] { tbl.Columns["ma_xb"] };

            dgvDanhSach.DataSource = tbl;
            DongKetNoi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
            XoaDuLieuForm();
        }

        
        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _vt = e.RowIndex;
            if (_vt < 0) return;

            var row = _ds.Tables["tblNhaXuatBan"].Rows[_vt];
            txtMaXB.Text = row["ma_xb"].ToString().Trim();      
            txtTenXB.Text = row["ten_xb"].ToString().Trim();
            txtDiaChi.Text = row["dia_chi"] == DBNull.Value ? "" : row["dia_chi"].ToString().Trim();
        }

        private void btnChinhSuaThongTin_Click(object sender, EventArgs e)
        {
            if (_vt == -1)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để chỉnh sửa!");
                return;
            }

            try
            {
                var tbl = _ds.Tables["tblNhaXuatBan"];
                DataRow row = tbl.Rows[_vt];
                string ten = txtTenXB.Text.Trim();
                string diachi = txtDiaChi.Text.Trim();

                if (string.IsNullOrWhiteSpace(ten))
                {
                    MessageBox.Show("Tên NXB không được để trống!");
                    txtTenXB.Focus();
                    return;
                }

                row.BeginEdit();
                row["ten_xb"] = ten;
                row["dia_chi"] = string.IsNullOrWhiteSpace(diachi) ? (object)DBNull.Value : diachi;
                row.EndEdit();

                int kq = _adapter.Update(tbl);
                if (kq > 0)
                {
                    MessageBox.Show("Chỉnh sửa dữ liệu thành công!");
                    HienThiDuLieu();
                    XoaDuLieuForm();
                }
                else
                {
                    MessageBox.Show("Chỉnh sửa dữ liệu không thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chỉnh sửa: " + ex.Message);
            }
        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
