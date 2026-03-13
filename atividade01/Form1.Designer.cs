namespace atividade01
{
    partial class Form1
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
            this.txtCampo = new System.Windows.Forms.TextBox();
            this.btnIdade = new System.Windows.Forms.Button();
            this.btnTabuada = new System.Windows.Forms.Button();
            this.btnVerificarLetra = new System.Windows.Forms.Button();
            this.btnAprendendo = new System.Windows.Forms.Button();
            this.btnContar10 = new System.Windows.Forms.Button();
            this.btnJogar = new System.Windows.Forms.Button();
            this.lbResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtCampo
            // 
            this.txtCampo.Location = new System.Drawing.Point(41, 60);
            this.txtCampo.Name = "txtCampo";
            this.txtCampo.Size = new System.Drawing.Size(231, 20);
            this.txtCampo.TabIndex = 0;
            this.txtCampo.TextChanged += new System.EventHandler(this.txtCampo_TextChanged);
            // 
            // btnIdade
            // 
            this.btnIdade.BackColor = System.Drawing.Color.Transparent;
            this.btnIdade.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIdade.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIdade.Location = new System.Drawing.Point(39, 132);
            this.btnIdade.Name = "btnIdade";
            this.btnIdade.Size = new System.Drawing.Size(114, 50);
            this.btnIdade.TabIndex = 1;
            this.btnIdade.Text = "Calcular idade";
            this.btnIdade.UseVisualStyleBackColor = false;
            this.btnIdade.Click += new System.EventHandler(this.btnIdade_Click);
            // 
            // btnTabuada
            // 
            this.btnTabuada.BackColor = System.Drawing.Color.Transparent;
            this.btnTabuada.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTabuada.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnTabuada.Location = new System.Drawing.Point(158, 132);
            this.btnTabuada.Name = "btnTabuada";
            this.btnTabuada.Size = new System.Drawing.Size(114, 50);
            this.btnTabuada.TabIndex = 2;
            this.btnTabuada.Text = "Calcular Tabuada";
            this.btnTabuada.UseVisualStyleBackColor = false;
            this.btnTabuada.Click += new System.EventHandler(this.btnTabuada_Click);
            // 
            // btnVerificarLetra
            // 
            this.btnVerificarLetra.BackColor = System.Drawing.Color.Transparent;
            this.btnVerificarLetra.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVerificarLetra.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnVerificarLetra.Location = new System.Drawing.Point(39, 186);
            this.btnVerificarLetra.Name = "btnVerificarLetra";
            this.btnVerificarLetra.Size = new System.Drawing.Size(114, 50);
            this.btnVerificarLetra.TabIndex = 3;
            this.btnVerificarLetra.Text = "Verificar Letra";
            this.btnVerificarLetra.UseVisualStyleBackColor = false;
            // 
            // btnAprendendo
            // 
            this.btnAprendendo.BackColor = System.Drawing.Color.Transparent;
            this.btnAprendendo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAprendendo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAprendendo.Location = new System.Drawing.Point(158, 186);
            this.btnAprendendo.Name = "btnAprendendo";
            this.btnAprendendo.Size = new System.Drawing.Size(114, 50);
            this.btnAprendendo.TabIndex = 4;
            this.btnAprendendo.Text = "Estou Aprendendo";
            this.btnAprendendo.UseVisualStyleBackColor = false;
            this.btnAprendendo.Click += new System.EventHandler(this.btnAprendendo_Click);
            // 
            // btnContar10
            // 
            this.btnContar10.BackColor = System.Drawing.Color.Transparent;
            this.btnContar10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnContar10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnContar10.Location = new System.Drawing.Point(39, 243);
            this.btnContar10.Name = "btnContar10";
            this.btnContar10.Size = new System.Drawing.Size(114, 50);
            this.btnContar10.TabIndex = 5;
            this.btnContar10.Text = "Contar até 10";
            this.btnContar10.UseVisualStyleBackColor = false;
            this.btnContar10.Click += new System.EventHandler(this.btnContar10_Click);
            // 
            // btnJogar
            // 
            this.btnJogar.BackColor = System.Drawing.Color.Transparent;
            this.btnJogar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnJogar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnJogar.Location = new System.Drawing.Point(158, 243);
            this.btnJogar.Name = "btnJogar";
            this.btnJogar.Size = new System.Drawing.Size(114, 50);
            this.btnJogar.TabIndex = 6;
            this.btnJogar.Text = "Mini Jogo";
            this.btnJogar.UseVisualStyleBackColor = false;
            // 
            // lbResultado
            // 
            this.lbResultado.AutoSize = true;
            this.lbResultado.BackColor = System.Drawing.Color.Transparent;
            this.lbResultado.Location = new System.Drawing.Point(38, 83);
            this.lbResultado.Name = "lbResultado";
            this.lbResultado.Size = new System.Drawing.Size(55, 13);
            this.lbResultado.TabIndex = 7;
            this.lbResultado.Text = "Resultado";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.BackgroundImage = global::atividade01.Properties.Resources._5_coisas_engracadas_que_os_gatos_fazem_21282_600;
            this.ClientSize = new System.Drawing.Size(309, 450);
            this.Controls.Add(this.lbResultado);
            this.Controls.Add(this.btnJogar);
            this.Controls.Add(this.btnContar10);
            this.Controls.Add(this.btnAprendendo);
            this.Controls.Add(this.btnVerificarLetra);
            this.Controls.Add(this.btnTabuada);
            this.Controls.Add(this.btnIdade);
            this.Controls.Add(this.txtCampo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCampo;
        private System.Windows.Forms.Button btnIdade;
        private System.Windows.Forms.Button btnTabuada;
        private System.Windows.Forms.Button btnVerificarLetra;
        private System.Windows.Forms.Button btnAprendendo;
        private System.Windows.Forms.Button btnContar10;
        private System.Windows.Forms.Button btnJogar;
        private System.Windows.Forms.Label lbResultado;
    }
}

