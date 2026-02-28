namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class DangNhapForm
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
            label1 = new Label();
            txtUserName = new TextBox();
            btnDangNhap = new Button();
            txtPassWord = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(373, 55);
            label1.Name = "label1";
            label1.Size = new Size(296, 40);
            label1.TabIndex = 0;
            label1.Text = "Đăng Nhập Hệ Thống";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(373, 136);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(296, 27);
            txtUserName.TabIndex = 1;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.Blue;
            btnDangNhap.Location = new Point(427, 253);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(172, 37);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            // 
            // txtPassWord
            // 
            txtPassWord.Location = new Point(373, 195);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.Size = new Size(296, 27);
            txtPassWord.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(212, 135);
            label2.Name = "label2";
            label2.Size = new Size(131, 27);
            label2.TabIndex = 3;
            label2.Text = "User name:";
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(212, 191);
            label3.Name = "label3";
            label3.Size = new Size(122, 31);
            label3.TabIndex = 3;
            label3.Text = "Pass word:";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.Blue;
            btnThoat.Location = new Point(427, 310);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(172, 40);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // DangNhapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(990, 541);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(txtPassWord);
            Controls.Add(txtUserName);
            Controls.Add(label1);
            Name = "DangNhapForm";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUserName;
        private Button btnDangNhap;
        private TextBox txtPassWord;
        private Label label2;
        private Label label3;
        private Button btnThoat;
    }
}