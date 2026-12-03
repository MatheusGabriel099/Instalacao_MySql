namespace Instalacao_MySql
{
    partial class Frm_Instalacao
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Instalacao));
            this.Lbl_Instalacao = new System.Windows.Forms.Label();
            this.Lbl_Telefone = new System.Windows.Forms.Label();
            this.Lbl_Cpf = new System.Windows.Forms.Label();
            this.Lbl_Rg = new System.Windows.Forms.Label();
            this.Lbl_DigiteNotificacao = new System.Windows.Forms.Label();
            this.Txt_message = new System.Windows.Forms.TextBox();
            this.Btn_Menssagem = new System.Windows.Forms.Button();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.maskedTextBox2 = new System.Windows.Forms.MaskedTextBox();
            this.maskedTextBox3 = new System.Windows.Forms.MaskedTextBox();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.SuspendLayout();
            // 
            // Lbl_Instalacao
            // 
            this.Lbl_Instalacao.AutoSize = true;
            this.Lbl_Instalacao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Instalacao.ForeColor = System.Drawing.Color.White;
            this.Lbl_Instalacao.Location = new System.Drawing.Point(60, 72);
            this.Lbl_Instalacao.Name = "Lbl_Instalacao";
            this.Lbl_Instalacao.Size = new System.Drawing.Size(677, 21);
            this.Lbl_Instalacao.TabIndex = 0;
            this.Lbl_Instalacao.Text = "Instalação do MySql: Botão direito no nome do projeto, Nuget, Procurar, My Sql In" +
    "stalar";
            // 
            // Lbl_Telefone
            // 
            this.Lbl_Telefone.AutoSize = true;
            this.Lbl_Telefone.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Telefone.ForeColor = System.Drawing.Color.White;
            this.Lbl_Telefone.Location = new System.Drawing.Point(60, 156);
            this.Lbl_Telefone.Name = "Lbl_Telefone";
            this.Lbl_Telefone.Size = new System.Drawing.Size(80, 21);
            this.Lbl_Telefone.TabIndex = 1;
            this.Lbl_Telefone.Text = "Telefone:";
            // 
            // Lbl_Cpf
            // 
            this.Lbl_Cpf.AutoSize = true;
            this.Lbl_Cpf.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Cpf.ForeColor = System.Drawing.Color.White;
            this.Lbl_Cpf.Location = new System.Drawing.Point(64, 200);
            this.Lbl_Cpf.Name = "Lbl_Cpf";
            this.Lbl_Cpf.Size = new System.Drawing.Size(42, 21);
            this.Lbl_Cpf.TabIndex = 2;
            this.Lbl_Cpf.Text = "CPF:";
            // 
            // Lbl_Rg
            // 
            this.Lbl_Rg.AutoSize = true;
            this.Lbl_Rg.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Rg.ForeColor = System.Drawing.Color.White;
            this.Lbl_Rg.Location = new System.Drawing.Point(64, 243);
            this.Lbl_Rg.Name = "Lbl_Rg";
            this.Lbl_Rg.Size = new System.Drawing.Size(35, 21);
            this.Lbl_Rg.TabIndex = 3;
            this.Lbl_Rg.Text = "RG:";
            // 
            // Lbl_DigiteNotificacao
            // 
            this.Lbl_DigiteNotificacao.AutoSize = true;
            this.Lbl_DigiteNotificacao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_DigiteNotificacao.ForeColor = System.Drawing.Color.White;
            this.Lbl_DigiteNotificacao.Location = new System.Drawing.Point(64, 374);
            this.Lbl_DigiteNotificacao.Name = "Lbl_DigiteNotificacao";
            this.Lbl_DigiteNotificacao.Size = new System.Drawing.Size(169, 21);
            this.Lbl_DigiteNotificacao.TabIndex = 4;
            this.Lbl_DigiteNotificacao.Text = "Digite A Notificação:";
            // 
            // Txt_message
            // 
            this.Txt_message.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_message.Location = new System.Drawing.Point(239, 309);
            this.Txt_message.Multiline = true;
            this.Txt_message.Name = "Txt_message";
            this.Txt_message.Size = new System.Drawing.Size(369, 158);
            this.Txt_message.TabIndex = 5;
            // 
            // Btn_Menssagem
            // 
            this.Btn_Menssagem.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Btn_Menssagem.FlatAppearance.BorderSize = 2;
            this.Btn_Menssagem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.Btn_Menssagem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.Btn_Menssagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Menssagem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Menssagem.ForeColor = System.Drawing.Color.White;
            this.Btn_Menssagem.Location = new System.Drawing.Point(397, 503);
            this.Btn_Menssagem.Name = "Btn_Menssagem";
            this.Btn_Menssagem.Size = new System.Drawing.Size(103, 30);
            this.Btn_Menssagem.TabIndex = 6;
            this.Btn_Menssagem.Text = "Mensagem";
            this.Btn_Menssagem.UseVisualStyleBackColor = true;
            this.Btn_Menssagem.Click += new System.EventHandler(this.Btn_Menssagem_Click);
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(146, 157);
            this.maskedTextBox1.Mask = "(00) 00000-0000";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(87, 20);
            this.maskedTextBox1.TabIndex = 7;
            // 
            // maskedTextBox2
            // 
            this.maskedTextBox2.Location = new System.Drawing.Point(112, 203);
            this.maskedTextBox2.Mask = "000.000.000-00";
            this.maskedTextBox2.Name = "maskedTextBox2";
            this.maskedTextBox2.Size = new System.Drawing.Size(90, 20);
            this.maskedTextBox2.TabIndex = 8;
            // 
            // maskedTextBox3
            // 
            this.maskedTextBox3.Location = new System.Drawing.Point(112, 243);
            this.maskedTextBox3.Mask = "00.000.000-0";
            this.maskedTextBox3.Name = "maskedTextBox3";
            this.maskedTextBox3.Size = new System.Drawing.Size(80, 20);
            this.maskedTextBox3.TabIndex = 9;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // Frm_Instalacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(955, 562);
            this.Controls.Add(this.maskedTextBox3);
            this.Controls.Add(this.maskedTextBox2);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.Btn_Menssagem);
            this.Controls.Add(this.Txt_message);
            this.Controls.Add(this.Lbl_DigiteNotificacao);
            this.Controls.Add(this.Lbl_Rg);
            this.Controls.Add(this.Lbl_Cpf);
            this.Controls.Add(this.Lbl_Telefone);
            this.Controls.Add(this.Lbl_Instalacao);
            this.Name = "Frm_Instalacao";
            this.Text = "Instalação do MySql";
            this.Load += new System.EventHandler(this.Frm_Instalacao_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl_Instalacao;
        private System.Windows.Forms.Label Lbl_Telefone;
        private System.Windows.Forms.Label Lbl_Cpf;
        private System.Windows.Forms.Label Lbl_Rg;
        private System.Windows.Forms.Label Lbl_DigiteNotificacao;
        private System.Windows.Forms.TextBox Txt_message;
        private System.Windows.Forms.Button Btn_Menssagem;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.MaskedTextBox maskedTextBox2;
        private System.Windows.Forms.MaskedTextBox maskedTextBox3;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}

