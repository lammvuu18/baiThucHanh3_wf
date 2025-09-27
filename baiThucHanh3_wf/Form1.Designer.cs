namespace baiThucHanh3_wf
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            cboSo = new ComboBox();
            btnCapNhat = new Button();
            txtSo = new TextBox();
            groupBox2 = new GroupBox();
            lstUocSo = new ListBox();
            btnTongUoc = new Button();
            btnSoLuongUocChan = new Button();
            btnSoLuongUocNguyenTo = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboSo);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtSo);
            groupBox1.Location = new Point(35, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(329, 174);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập số";
            // 
            // cboSo
            // 
            cboSo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSo.FormattingEnabled = true;
            cboSo.Location = new Point(15, 95);
            cboSo.Name = "cboSo";
            cboSo.Size = new Size(296, 33);
            cboSo.TabIndex = 3;
            cboSo.SelectedIndexChanged += cboSo_SelectedIndexChanged;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(199, 40);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(112, 34);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtSo
            // 
            txtSo.Location = new Point(15, 40);
            txtSo.Name = "txtSo";
            txtSo.Size = new Size(150, 31);
            txtSo.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstUocSo);
            groupBox2.Location = new Point(437, 30);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(311, 174);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các ước số";
            // 
            // lstUocSo
            // 
            lstUocSo.FormattingEnabled = true;
            lstUocSo.ItemHeight = 25;
            lstUocSo.Location = new Point(23, 30);
            lstUocSo.Name = "lstUocSo";
            lstUocSo.Size = new Size(263, 129);
            lstUocSo.TabIndex = 4;
            // 
            // btnTongUoc
            // 
            btnTongUoc.Location = new Point(444, 241);
            btnTongUoc.Name = "btnTongUoc";
            btnTongUoc.Size = new Size(279, 34);
            btnTongUoc.TabIndex = 5;
            btnTongUoc.Text = "Tổng các ước số";
            btnTongUoc.UseVisualStyleBackColor = true;
            btnTongUoc.Click += btnTongUoc_Click;
            // 
            // btnSoLuongUocChan
            // 
            btnSoLuongUocChan.Location = new Point(444, 304);
            btnSoLuongUocChan.Name = "btnSoLuongUocChan";
            btnSoLuongUocChan.Size = new Size(279, 34);
            btnSoLuongUocChan.TabIndex = 6;
            btnSoLuongUocChan.Text = "Số lượng các ước số chẵn";
            btnSoLuongUocChan.UseVisualStyleBackColor = true;
            btnSoLuongUocChan.Click += btnSoLuongUocChan_Click;
            // 
            // btnSoLuongUocNguyenTo
            // 
            btnSoLuongUocNguyenTo.Location = new Point(444, 367);
            btnSoLuongUocNguyenTo.Name = "btnSoLuongUocNguyenTo";
            btnSoLuongUocNguyenTo.Size = new Size(279, 34);
            btnSoLuongUocNguyenTo.TabIndex = 7;
            btnSoLuongUocNguyenTo.Text = "Số lượng các ước số nguyên tố";
            btnSoLuongUocNguyenTo.UseVisualStyleBackColor = true;
            btnSoLuongUocNguyenTo.Click += button4_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(250, 367);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(143, 34);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnSoLuongUocNguyenTo);
            Controls.Add(btnSoLuongUocChan);
            Controls.Add(btnTongUoc);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnCapNhat;
        private TextBox txtSo;
        private ComboBox cboSo;
        private GroupBox groupBox2;
        private ListBox lstUocSo;
        private Button btnTongUoc;
        private Button btnSoLuongUocChan;
        private Button btnSoLuongUocNguyenTo;
        private Button btnThoat;
    }
}
