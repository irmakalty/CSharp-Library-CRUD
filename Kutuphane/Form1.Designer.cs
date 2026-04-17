namespace Kutuphane
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.grid_Liste = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.btnKitapEkle = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.KitapID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KitapAdi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Yazar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KitapTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SayfaSayisi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_KayitGuncelle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_Sil = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Liste)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.LightCyan;
            this.label1.Location = new System.Drawing.Point(28, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kitap Listesi";
            // 
            // grid_Liste
            // 
            this.grid_Liste.AllowUserToAddRows = false;
            this.grid_Liste.AllowUserToDeleteRows = false;
            this.grid_Liste.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grid_Liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_Liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.KitapID,
            this.KitapAdi,
            this.Yazar,
            this.KitapTuru,
            this.SayfaSayisi,
            this.btn_KayitGuncelle,
            this.btn_Sil});
            this.grid_Liste.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grid_Liste.Location = new System.Drawing.Point(12, 99);
            this.grid_Liste.Name = "grid_Liste";
            this.grid_Liste.ReadOnly = true;
            this.grid_Liste.RowHeadersWidth = 51;
            this.grid_Liste.RowTemplate.Height = 24;
            this.grid_Liste.Size = new System.Drawing.Size(1368, 423);
            this.grid_Liste.TabIndex = 1;
            this.grid_Liste.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_Liste_CellClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.Navy;
            this.button1.Location = new System.Drawing.Point(205, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 41);
            this.button1.TabIndex = 2;
            this.button1.Text = "*Güncelle*";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnKitapEkle
            // 
            this.btnKitapEkle.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnKitapEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKitapEkle.ForeColor = System.Drawing.Color.Navy;
            this.btnKitapEkle.Location = new System.Drawing.Point(765, 29);
            this.btnKitapEkle.Name = "btnKitapEkle";
            this.btnKitapEkle.Size = new System.Drawing.Size(135, 41);
            this.btnKitapEkle.TabIndex = 3;
            this.btnKitapEkle.Text = "Kitap Ekle";
            this.btnKitapEkle.UseVisualStyleBackColor = false;
            this.btnKitapEkle.Click += new System.EventHandler(this.btnKitapEkle_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(383, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "label2";
            // 
            // KitapID
            // 
            this.KitapID.HeaderText = "Kitap ID";
            this.KitapID.MinimumWidth = 6;
            this.KitapID.Name = "KitapID";
            this.KitapID.ReadOnly = true;
            this.KitapID.Width = 125;
            // 
            // KitapAdi
            // 
            this.KitapAdi.HeaderText = "Kitap Adı";
            this.KitapAdi.MinimumWidth = 6;
            this.KitapAdi.Name = "KitapAdi";
            this.KitapAdi.ReadOnly = true;
            this.KitapAdi.Width = 125;
            // 
            // Yazar
            // 
            this.Yazar.HeaderText = "Yazar ";
            this.Yazar.MinimumWidth = 6;
            this.Yazar.Name = "Yazar";
            this.Yazar.ReadOnly = true;
            this.Yazar.Width = 125;
            // 
            // KitapTuru
            // 
            this.KitapTuru.HeaderText = "Kitap Türü";
            this.KitapTuru.MinimumWidth = 6;
            this.KitapTuru.Name = "KitapTuru";
            this.KitapTuru.ReadOnly = true;
            this.KitapTuru.Width = 125;
            // 
            // SayfaSayisi
            // 
            this.SayfaSayisi.HeaderText = "Sayfa Sayısı";
            this.SayfaSayisi.MinimumWidth = 6;
            this.SayfaSayisi.Name = "SayfaSayisi";
            this.SayfaSayisi.ReadOnly = true;
            this.SayfaSayisi.Width = 125;
            // 
            // btn_KayitGuncelle
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Red;
            dataGridViewCellStyle3.NullValue = "Güncelle";
            this.btn_KayitGuncelle.DefaultCellStyle = dataGridViewCellStyle3;
            this.btn_KayitGuncelle.HeaderText = "Güncelle";
            this.btn_KayitGuncelle.MinimumWidth = 6;
            this.btn_KayitGuncelle.Name = "btn_KayitGuncelle";
            this.btn_KayitGuncelle.ReadOnly = true;
            this.btn_KayitGuncelle.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.btn_KayitGuncelle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.btn_KayitGuncelle.Width = 125;
            // 
            // btn_Sil
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.NullValue = "Sil";
            this.btn_Sil.DefaultCellStyle = dataGridViewCellStyle4;
            this.btn_Sil.HeaderText = "Sil";
            this.btn_Sil.MinimumWidth = 6;
            this.btn_Sil.Name = "btn_Sil";
            this.btn_Sil.ReadOnly = true;
            this.btn_Sil.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(1392, 544);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnKitapEkle);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.grid_Liste);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid_Liste)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grid_Liste;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnKitapEkle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn KitapID;
        private System.Windows.Forms.DataGridViewTextBoxColumn KitapAdi;
        private System.Windows.Forms.DataGridViewTextBoxColumn Yazar;
        private System.Windows.Forms.DataGridViewTextBoxColumn KitapTuru;
        private System.Windows.Forms.DataGridViewTextBoxColumn SayfaSayisi;
        private System.Windows.Forms.DataGridViewButtonColumn btn_KayitGuncelle;
        private System.Windows.Forms.DataGridViewButtonColumn btn_Sil;
    }
}

