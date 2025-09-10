using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Headers;
using TraCuuThue.DTOs;
using HtmlAgilityPack;
using System.IO;
using System.Xml.Linq;


namespace TraCuuThue
{
    public partial class FTraCuuThue : Form
    {

        public FTraCuuThue()
        {
            InitializeComponent();
        }
        private string _sessionId = ""; 
        private thue _data = null;
        private async void FTraCuuThue_Load(object sender, EventArgs e)
        {
            await LoadCaptchaAsync();
        }
        private async Task LoadCaptchaAsync()
        {
            using (var handler = new HttpClientHandler { UseCookies = false })
            using (var client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7003/api/doanhNghiep/captcha");
                response.EnsureSuccessStatusCode();

                // Lấy sessionId từ header
                if (response.Headers.TryGetValues("X-Session-Id", out var values))
                {
                    _sessionId = values.FirstOrDefault();
                }

                // Hiển thị ảnh captcha
                var bytes = await response.Content.ReadAsByteArrayAsync();
                using (var ms = new MemoryStream(bytes))
                {
                    picCapcha.Image = Image.FromStream(ms);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnDongY_Click(object sender, EventArgs e)
        {
            if (_data == null)
            {
                MessageBox.Show("Chưa có dữ liệu để lưu!", "Thông báo");
                return;
            }

            using (var handler = new HttpClientHandler { UseCookies = false })
            using (var client = new HttpClient(handler))
            {
                var apiUrl = "https://localhost:7003/api/doanhNghiep/luu-data";

                var json = System.Text.Json.JsonSerializer.Serialize(_data);
                var contentJson = new StringContent(json, Encoding.UTF8, "application/json");

                var saveResponse = await client.PostAsync(apiUrl, contentJson);
                var saveResult = await saveResponse.Content.ReadAsStringAsync();

                if (saveResponse.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã lưu thành công vào database!\n" + saveResult, "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi khi lưu DB: " + saveResult, "Thông báo");
                }
            }
        }

        private async void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                var mst = txtNhapVao.Text.Trim();
                var captcha = txtCapCha.Text.Trim();

                if (string.IsNullOrEmpty(mst) || string.IsNullOrEmpty(captcha))
                {
                    MessageBox.Show("Vui lòng nhập Mã số thuế và Captcha!", "Thiếu dữ liệu");
                    return;
                }

                using (var handler = new HttpClientHandler { UseCookies = false })
                using (var client = new HttpClient(handler))
                {
                    if (!string.IsNullOrEmpty(_sessionId))
                        client.DefaultRequestHeaders.TryAddWithoutValidation("X-Session-Id", _sessionId);

                    var formData = new MultipartFormDataContent
            {
                { new StringContent(mst), "mst" },
                { new StringContent(captcha), "captcha" }
            };

                    var response = await client.PostAsync("https://localhost:7003/api/doanhNghiep/tra-cuu", formData);
                    var content = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("API lỗi: " + content, "Lỗi tra cứu");
                        await LoadCaptchaAsync();
                        return;
                    }

                    _data = System.Text.Json.JsonSerializer.Deserialize<thue>(
                        content,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    if (_data == null)
                    {
                        MessageBox.Show("Không có dữ liệu trả về từ API!", "Thông báo");
                        await LoadCaptchaAsync();
                        return;
                    }

                    // Hiển thị kết quả
                    dgvThongTin.Rows.Clear();
                    dgvThongTin.Columns.Clear();
                    dgvThongTin.Columns.Add("ThongTin", "Thông tin");
                    dgvThongTin.Columns.Add("DuLieu", "Dữ liệu");

                    dgvThongTin.Rows.Add("Mã số thuế", _data.MaSoThue);
                    dgvThongTin.Rows.Add("Tên NNT", _data.TenNguoiNopThue);
                    dgvThongTin.Rows.Add("Địa chỉ", _data.DiaChi);
                    dgvThongTin.Rows.Add("Cơ quan thuế", _data.QuanLyThue);
                    dgvThongTin.Rows.Add("Trạng thái MST", _data.TrangThaiMST);

                    dgvDanhSach.Rows.Clear();
                    dgvDanhSach.Rows.Add(_data.TenNguoiNopThue);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu: " + ex.Message);
            }
        }
        
    }
}
