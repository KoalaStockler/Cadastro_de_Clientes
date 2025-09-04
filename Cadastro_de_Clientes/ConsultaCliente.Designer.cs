namespace Cadastro_de_Clientes
{
    partial class ConsultaCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaCliente));
            this.gridCli = new System.Windows.Forms.DataGridView();
            this.buttonListarCli = new System.Windows.Forms.Button();
            this.buttonFechar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridCli)).BeginInit();
            this.SuspendLayout();
            // 
            // gridCli
            // 
            this.gridCli.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCli.Location = new System.Drawing.Point(29, 31);
            this.gridCli.Name = "gridCli";
            this.gridCli.Size = new System.Drawing.Size(484, 391);
            this.gridCli.TabIndex = 0;
            // 
            // buttonListarCli
            // 
            this.buttonListarCli.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonListarCli.Location = new System.Drawing.Point(579, 97);
            this.buttonListarCli.Name = "buttonListarCli";
            this.buttonListarCli.Size = new System.Drawing.Size(158, 46);
            this.buttonListarCli.TabIndex = 1;
            this.buttonListarCli.Text = "Listar Clientes";
            this.buttonListarCli.UseVisualStyleBackColor = true;
            this.buttonListarCli.Click += new System.EventHandler(this.buttonListarCli_Click);
            // 
            // buttonFechar
            // 
            this.buttonFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFechar.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.buttonFechar.Image = ((System.Drawing.Image)(resources.GetObject("buttonFechar.Image")));
            this.buttonFechar.Location = new System.Drawing.Point(549, 193);
            this.buttonFechar.Name = "buttonFechar";
            this.buttonFechar.Size = new System.Drawing.Size(212, 92);
            this.buttonFechar.TabIndex = 7;
            this.buttonFechar.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.buttonFechar.UseVisualStyleBackColor = true;
            this.buttonFechar.Click += new System.EventHandler(this.buttonFechar_Click);
            // 
            // ConsultaCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonFechar);
            this.Controls.Add(this.buttonListarCli);
            this.Controls.Add(this.gridCli);
            this.Name = "ConsultaCliente";
            this.Text = "ConsultaCliente";
            this.Load += new System.EventHandler(this.ConsultaCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridCli)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridCli;
        private System.Windows.Forms.Button buttonListarCli;
        private System.Windows.Forms.Button buttonFechar;
    }
}