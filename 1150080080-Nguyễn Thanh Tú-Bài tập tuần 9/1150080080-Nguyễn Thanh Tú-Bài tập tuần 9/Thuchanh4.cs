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
    public partial class Thuchanh4 : Form
    {
        
        private readonly string connStr =
            "Host=localhost;Port=5432;Database=quanlybansach;Username=postgres;Password=Devilking147;";

        private NpgsqlConnection _conn = null;
        private NpgsqlDataAdapter _adapter = null;
        private DataSet _ds = null;
        private int _vt = -1;   

        public Thuchanh4()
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
            _vt = -1;
            DongKetNoi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _vt = e.RowIndex;
        }

        private void btnXoaDuLieu_Click(object sender, EventArgs e)
        {
            if (_vt == -1)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có thực sự muốn xóa hay không?",
                "Cảnh báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (confirm != DialogResult.Yes) return;

            try
            {
                var tbl = _ds.Tables["tblNhaXuatBan"];
                DataRow row = tbl.Rows[_vt];
                row.Delete();                     

                int kq = _adapter.Update(tbl);     
                if (kq > 0)
                {
                    MessageBox.Show("Xóa dữ liệu thành công!");
                    HienThiDuLieu();
                }
                else
                {
                    MessageBox.Show("Xóa dữ liệu không thành công!");
                }
            }
            catch (PostgresException pgx) when (pgx.SqlState == "23503")
            {
                MessageBox.Show("Không thể xóa vì đang được tham chiếu ở bảng khác (ràng buộc khóa ngoại).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
