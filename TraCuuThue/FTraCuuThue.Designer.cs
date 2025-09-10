namespace TraCuuThue
{
    partial class FTraCuuThue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtNhapVao = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.pHeader = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.picCapcha = new System.Windows.Forms.PictureBox();
            this.txtCapCha = new System.Windows.Forms.TextBox();
            this.pCty = new System.Windows.Forms.Panel();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.txtTenCongTy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pThongTin = new System.Windows.Forms.Panel();
            this.dgvThongTin = new System.Windows.Forms.DataGridView();
            this.txtThongTin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDuLieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pBottom = new System.Windows.Forms.Panel();
            this.btnHuyBo = new System.Windows.Forms.Button();
            this.btnDongY = new System.Windows.Forms.Button();
            this.pHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCapcha)).BeginInit();
            this.pCty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.pThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongTin)).BeginInit();
            this.pBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm theo tên công ty, mã số thuế";
            // 
            // txtNhapVao
            // 
            this.txtNhapVao.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhapVao.Location = new System.Drawing.Point(293, 20);
            this.txtNhapVao.Name = "txtNhapVao";
            this.txtNhapVao.Size = new System.Drawing.Size(260, 29);
            this.txtNhapVao.TabIndex = 1;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.ForeColor = System.Drawing.Color.Black;
            this.btnTim.Location = new System.Drawing.Point(420, 118);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(133, 30);
            this.btnTim.TabIndex = 3;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // pHeader
            // 
            this.pHeader.AutoSize = true;
            this.pHeader.BackColor = System.Drawing.Color.LightBlue;
            this.pHeader.Controls.Add(this.label2);
            this.pHeader.Controls.Add(this.picCapcha);
            this.pHeader.Controls.Add(this.txtCapCha);
            this.pHeader.Controls.Add(this.btnTim);
            this.pHeader.Controls.Add(this.label1);
            this.pHeader.Controls.Add(this.txtNhapVao);
            this.pHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pHeader.Location = new System.Drawing.Point(5, 5);
            this.pHeader.Name = "pHeader";
            this.pHeader.Padding = new System.Windows.Forms.Padding(10);
            this.pHeader.Size = new System.Drawing.Size(916, 161);
            this.pHeader.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(167, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nhập Captcha";
            // 
            // picCapcha
            // 
            this.picCapcha.BackColor = System.Drawing.Color.Gray;
            this.picCapcha.Location = new System.Drawing.Point(576, 61);
            this.picCapcha.Name = "picCapcha";
            this.picCapcha.Size = new System.Drawing.Size(110, 43);
            this.picCapcha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCapcha.TabIndex = 5;
            this.picCapcha.TabStop = false;
            // 
            // txtCapCha
            // 
            this.txtCapCha.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCapCha.Location = new System.Drawing.Point(293, 70);
            this.txtCapCha.Name = "txtCapCha";
            this.txtCapCha.Size = new System.Drawing.Size(260, 29);
            this.txtCapCha.TabIndex = 4;
            // 
            // pCty
            // 
            this.pCty.Controls.Add(this.dgvDanhSach);
            this.pCty.Dock = System.Windows.Forms.DockStyle.Left;
            this.pCty.Location = new System.Drawing.Point(5, 166);
            this.pCty.Name = "pCty";
            this.pCty.Size = new System.Drawing.Size(425, 386);
            this.pCty.TabIndex = 5;
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtTenCongTy});
            this.dgvDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSach.GridColor = System.Drawing.SystemColors.ControlLight;
            this.dgvDanhSach.Location = new System.Drawing.Point(0, 0);
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.Size = new System.Drawing.Size(425, 386);
            this.dgvDanhSach.TabIndex = 0;
            // 
            // txtTenCongTy
            // 
            this.txtTenCongTy.HeaderText = "Tên công ty";
            this.txtTenCongTy.Name = "txtTenCongTy";
            // 
            // pThongTin
            // 
            this.pThongTin.Controls.Add(this.dgvThongTin);
            this.pThongTin.Dock = System.Windows.Forms.DockStyle.Right;
            this.pThongTin.Location = new System.Drawing.Point(436, 166);
            this.pThongTin.Name = "pThongTin";
            this.pThongTin.Size = new System.Drawing.Size(485, 386);
            this.pThongTin.TabIndex = 6;
            // 
            // dgvThongTin
            // 
            this.dgvThongTin.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongTin.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvThongTin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongTin.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtThongTin,
            this.txtDuLieu});
            this.dgvThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThongTin.Location = new System.Drawing.Point(0, 0);
            this.dgvThongTin.Name = "dgvThongTin";
            this.dgvThongTin.Size = new System.Drawing.Size(485, 386);
            this.dgvThongTin.TabIndex = 1;
            // 
            // txtThongTin
            // 
            this.txtThongTin.HeaderText = "Thông tin";
            this.txtThongTin.Name = "txtThongTin";
            // 
            // txtDuLieu
            // 
            this.txtDuLieu.HeaderText = "Dữ Liệu";
            this.txtDuLieu.Name = "txtDuLieu";
            // 
            // pBottom
            // 
            this.pBottom.BackColor = System.Drawing.Color.LightBlue;
            this.pBottom.Controls.Add(this.btnHuyBo);
            this.pBottom.Controls.Add(this.btnDongY);
            this.pBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pBottom.Location = new System.Drawing.Point(5, 552);
            this.pBottom.Name = "pBottom";
            this.pBottom.Size = new System.Drawing.Size(916, 68);
            this.pBottom.TabIndex = 6;
            // 
            // btnHuyBo
            // 
            this.btnHuyBo.BackColor = System.Drawing.Color.Pink;
            this.btnHuyBo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHuyBo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyBo.ForeColor = System.Drawing.Color.Black;
            this.btnHuyBo.ImageKey = "(none)";
            this.btnHuyBo.Location = new System.Drawing.Point(778, 22);
            this.btnHuyBo.Name = "btnHuyBo";
            this.btnHuyBo.Size = new System.Drawing.Size(96, 30);
            this.btnHuyBo.TabIndex = 5;
            this.btnHuyBo.Text = "Hủy bỏ";
            this.btnHuyBo.UseVisualStyleBackColor = false;
            this.btnHuyBo.Click += new System.EventHandler(this.btnHuyBo_Click);
            // 
            // btnDongY
            // 
            this.btnDongY.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnDongY.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDongY.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDongY.ForeColor = System.Drawing.Color.Black;
            this.btnDongY.Location = new System.Drawing.Point(667, 22);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(96, 30);
            this.btnDongY.TabIndex = 4;
            this.btnDongY.Text = "Đồng ý";
            this.btnDongY.UseVisualStyleBackColor = false;
            this.btnDongY.Click += new System.EventHandler(this.btnDongY_Click);
            // 
            // FTraCuuThue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 625);
            this.Controls.Add(this.pThongTin);
            this.Controls.Add(this.pCty);
            this.Controls.Add(this.pBottom);
            this.Controls.Add(this.pHeader);
            this.Name = "FTraCuuThue";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "Tra cứu doanh nghiệp";
            this.Load += new System.EventHandler(this.FTraCuuThue_Load);
            this.pHeader.ResumeLayout(false);
            this.pHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCapcha)).EndInit();
            this.pCty.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.pThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongTin)).EndInit();
            this.pBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNhapVao;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Panel pHeader;
        private System.Windows.Forms.Panel pCty;
        private System.Windows.Forms.Panel pThongTin;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.DataGridView dgvThongTin;
        private System.Windows.Forms.Panel pBottom;
        private System.Windows.Forms.Button btnHuyBo;
        private System.Windows.Forms.Button btnDongY;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtTenCongTy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtThongTin;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDuLieu;
        private System.Windows.Forms.PictureBox picCapcha;
        private System.Windows.Forms.TextBox txtCapCha;
        private System.Windows.Forms.Label label2;
    }
}

