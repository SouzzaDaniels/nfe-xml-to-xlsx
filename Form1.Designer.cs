namespace FormsProdut
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnSelecionarXml = new System.Windows.Forms.Button();
            this.lblCaminhoXml = new System.Windows.Forms.Label();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.btnValidar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.SuspendLayout();

            // btnSelecionarXml
            this.btnSelecionarXml.Location = new System.Drawing.Point(12, 12);
            this.btnSelecionarXml.Name = "btnSelecionarXml";
            this.btnSelecionarXml.Size = new System.Drawing.Size(160, 30);
            this.btnSelecionarXml.TabIndex = 0;
            this.btnSelecionarXml.Text = "Selecionar XML NFe";
            this.btnSelecionarXml.UseVisualStyleBackColor = true;
            this.btnSelecionarXml.Click += new System.EventHandler(this.btnSelecionarXml_Click);

            // lblCaminhoXml
            this.lblCaminhoXml.AutoSize = true;
            this.lblCaminhoXml.Location = new System.Drawing.Point(12, 55);
            this.lblCaminhoXml.Name = "lblCaminhoXml";
            this.lblCaminhoXml.TabIndex = 1;
            this.lblCaminhoXml.Text = "Nenhum arquivo selecionado";

            // dgvPreview
            this.dgvPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreview.Location = new System.Drawing.Point(12, 80);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.Size = new System.Drawing.Size(776, 330);
            this.dgvPreview.TabIndex = 2;
            this.dgvPreview.ReadOnly = true;
            this.dgvPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // btnValidar
            this.btnValidar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnValidar.Location = new System.Drawing.Point(12, 420);
            this.btnValidar.Name = "btnValidar";
            this.btnValidar.Size = new System.Drawing.Size(120, 28);
            this.btnValidar.TabIndex = 3;
            this.btnValidar.Text = "Validar";
            this.btnValidar.UseVisualStyleBackColor = true;
            this.btnValidar.Click += new System.EventHandler(this.btnValidar_Click);

            // btnExportar
            this.btnExportar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnExportar.Location = new System.Drawing.Point(668, 420);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(120, 28);
            this.btnExportar.TabIndex = 4;
            this.btnExportar.Text = "Exportar XLSX";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnValidar);
            this.Controls.Add(this.dgvPreview);
            this.Controls.Add(this.lblCaminhoXml);
            this.Controls.Add(this.btnSelecionarXml);
            this.Name = "Form1";
            this.Text = "FormsProdut";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnSelecionarXml;
        private System.Windows.Forms.Label lblCaminhoXml;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Button btnValidar;
        private System.Windows.Forms.Button btnExportar;
    }
}