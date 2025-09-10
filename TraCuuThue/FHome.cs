using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TraCuuThue.DTOs;

namespace TraCuuThue
{
    public partial class FHome : Form
    {
        public FHome()
        {
            InitializeComponent();
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            FTraCuuThue fTraCuuThue = new FTraCuuThue();
            fTraCuuThue.ShowDialog();
            FHome_Load(sender, e);
        }
        private async Task LoadDanhSachAsync()
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetAsync("https://localhost:7003/api/doanhNghiep/danh-sach");
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi load danh sách: " + json, "Thông báo");
                    return;
                }

                var list = System.Text.Json.JsonSerializer.Deserialize<List<thue>>(
                    json,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                dgvDanhSach.Rows.Clear();
                dgvDanhSach.Columns.Clear();

                dgvDanhSach.Columns.Add("MaSoThue", "Mã số thuế");
                dgvDanhSach.Columns.Add("TenNNT", "Tên NNT");
                dgvDanhSach.Columns.Add("DiaChi", "Địa chỉ");
                dgvDanhSach.Columns.Add("QuanLyThue", "Cơ quan thuế");
                dgvDanhSach.Columns.Add("TrangThaiMST", "Trạng thái");

                foreach (var dn in list)
                {
                    dgvDanhSach.Rows.Add(dn.MaSoThue, dn.TenNguoiNopThue, dn.DiaChi, dn.QuanLyThue, dn.TrangThaiMST);
                }
            }
        }

        private void FHome_Load(object sender, EventArgs e)
        {
            LoadDanhSachAsync();
        }
    }
}
