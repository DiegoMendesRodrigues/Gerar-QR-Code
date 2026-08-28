namespace Gerar_QR_Code
{
    partial class Form_Gerar_QR_Code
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Gerar_QR_Code));
            Pic_Qrcode = new PictureBox();
            Btn_Gerar = new Button();
            Cmb_Tipo = new ComboBox();
            Lbl_TipoConteudo = new Label();
            Lbl_Conteudo = new Label();
            Msk_Conteudo = new MaskedTextBox();
            Btn_Prosseguir = new Button();
            ((System.ComponentModel.ISupportInitialize)Pic_Qrcode).BeginInit();
            SuspendLayout();
            // 
            // Pic_Qrcode
            // 
            Pic_Qrcode.BackColor = Color.White;
            Pic_Qrcode.BorderStyle = BorderStyle.FixedSingle;
            Pic_Qrcode.Location = new Point(30, 30);
            Pic_Qrcode.Name = "Pic_Qrcode";
            Pic_Qrcode.Size = new Size(330, 330);
            Pic_Qrcode.SizeMode = PictureBoxSizeMode.Zoom;
            Pic_Qrcode.TabIndex = 0;
            Pic_Qrcode.TabStop = false;
            // 
            // Btn_Gerar
            // 
            Btn_Gerar.Enabled = false;
            Btn_Gerar.Location = new Point(30, 550);
            Btn_Gerar.Name = "Btn_Gerar";
            Btn_Gerar.Size = new Size(330, 60);
            Btn_Gerar.TabIndex = 1;
            Btn_Gerar.Text = "Gerar o QR Code";
            Btn_Gerar.UseVisualStyleBackColor = true;
            Btn_Gerar.Click += Btn_Gerar_Click;
            // 
            // Cmb_Tipo
            // 
            Cmb_Tipo.FormattingEnabled = true;
            Cmb_Tipo.Items.AddRange(new object[] { "Mensagem SMS", "Mensagem WhatsApp", "Telefone", "URL (Website)" });
            Cmb_Tipo.Location = new Point(30, 410);
            Cmb_Tipo.Name = "Cmb_Tipo";
            Cmb_Tipo.Size = new Size(246, 31);
            Cmb_Tipo.TabIndex = 2;
            // 
            // Lbl_TipoConteudo
            // 
            Lbl_TipoConteudo.AutoSize = true;
            Lbl_TipoConteudo.Location = new Point(30, 380);
            Lbl_TipoConteudo.Name = "Lbl_TipoConteudo";
            Lbl_TipoConteudo.Size = new Size(246, 23);
            Lbl_TipoConteudo.TabIndex = 3;
            Lbl_TipoConteudo.Text = "Tipo de Conteúdo do QR Code";
            // 
            // Lbl_Conteudo
            // 
            Lbl_Conteudo.AutoSize = true;
            Lbl_Conteudo.Location = new Point(30, 460);
            Lbl_Conteudo.Name = "Lbl_Conteudo";
            Lbl_Conteudo.Size = new Size(184, 23);
            Lbl_Conteudo.TabIndex = 4;
            Lbl_Conteudo.Text = "Conteúdo do QR Code";
            // 
            // Msk_Conteudo
            // 
            Msk_Conteudo.Enabled = false;
            Msk_Conteudo.Location = new Point(30, 490);
            Msk_Conteudo.Name = "Msk_Conteudo";
            Msk_Conteudo.Size = new Size(330, 30);
            Msk_Conteudo.TabIndex = 5;
            // 
            // Btn_Prosseguir
            // 
            Btn_Prosseguir.AccessibleDescription = "";
            Btn_Prosseguir.Location = new Point(300, 407);
            Btn_Prosseguir.Name = "Btn_Prosseguir";
            Btn_Prosseguir.Size = new Size(60, 35);
            Btn_Prosseguir.TabIndex = 6;
            Btn_Prosseguir.Text = "▶";
            Btn_Prosseguir.UseVisualStyleBackColor = true;
            Btn_Prosseguir.Click += Btn_Prosseguir_Click;
            // 
            // Form_Gerar_QR_Code
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(392, 643);
            Controls.Add(Btn_Prosseguir);
            Controls.Add(Msk_Conteudo);
            Controls.Add(Lbl_Conteudo);
            Controls.Add(Lbl_TipoConteudo);
            Controls.Add(Cmb_Tipo);
            Controls.Add(Btn_Gerar);
            Controls.Add(Pic_Qrcode);
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form_Gerar_QR_Code";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerar QR Code";
            ((System.ComponentModel.ISupportInitialize)Pic_Qrcode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Pic_Qrcode;
        private Button Btn_Gerar;
        private ComboBox Cmb_Tipo;
        private Label Lbl_TipoConteudo;
        private Label Lbl_Conteudo;
        private MaskedTextBox Msk_Conteudo;
        private Button Btn_Prosseguir;
    }
}
