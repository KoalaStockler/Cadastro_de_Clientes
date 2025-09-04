namespace Cadastro_de_Clientes
{
    partial class Painel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Painel));
            this.buttonCadCli = new System.Windows.Forms.Button();
            this.buttonConsultaCli = new System.Windows.Forms.Button();
            this.buttonFechar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonCadCli
            // 
            this.buttonCadCli.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCadCli.Location = new System.Drawing.Point(99, 158);
            this.buttonCadCli.Name = "buttonCadCli";
            this.buttonCadCli.Size = new System.Drawing.Size(221, 58);
            this.buttonCadCli.TabIndex = 0;
            this.buttonCadCli.Text = "Cadastro de Clientes";
            this.buttonCadCli.UseVisualStyleBackColor = true;
            this.buttonCadCli.Click += new System.EventHandler(this.buttonCadCli_Click);
            // 
            // buttonConsultaCli
            // 
            this.buttonConsultaCli.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonConsultaCli.Location = new System.Drawing.Point(484, 158);
            this.buttonConsultaCli.Name = "buttonConsultaCli";
            this.buttonConsultaCli.Size = new System.Drawing.Size(221, 58);
            this.buttonConsultaCli.TabIndex = 1;
            this.buttonConsultaCli.Text = "Consulta de Clientes";
            this.buttonConsultaCli.UseVisualStyleBackColor = true;
            this.buttonConsultaCli.Click += new System.EventHandler(this.buttonConsultaCli_Click);
            // 
            // buttonFechar
            // 
            this.buttonFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFechar.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.buttonFechar.Image = ((System.Drawing.Image)(resources.GetObject("buttonFechar.Image")));
            this.buttonFechar.Location = new System.Drawing.Point(260, 282);
            this.buttonFechar.Name = "buttonFechar";
            this.buttonFechar.Size = new System.Drawing.Size(254, 109);
            this.buttonFechar.TabIndex = 7;
            this.buttonFechar.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.buttonFechar.UseVisualStyleBackColor = true;
            this.buttonFechar.Click += new System.EventHandler(this.buttonFechar_Click);
            // 
            // Painel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonFechar);
            this.Controls.Add(this.buttonConsultaCli);
            this.Controls.Add(this.buttonCadCli);
            this.Name = "Painel";
            this.Text = "Painel";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCadCli;
        private System.Windows.Forms.Button buttonConsultaCli;
        private System.Windows.Forms.Button buttonFechar;
    }
}