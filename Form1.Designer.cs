using System.Windows.Forms;

namespace WinFormsOCR
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblArquivos;

        private System.Windows.Forms.Button btnSelecionarArquivo;
        private System.Windows.Forms.Button btnIniciarOCR;

        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitulo = new Label();
            panelLeft = new Panel();
            lblArquivos = new Label();
            btnSelecionarArquivo = new Button();
            btnIniciarOCR = new Button();
            txtResultado = new TextBox();
            lblStatus = new Label();
            panelHeader.SuspendLayout();
            panelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new System.Drawing.Point(234, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new System.Drawing.Size(866, 55);
            panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.Location = new System.Drawing.Point(252, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(338, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "OCR - Processamento de Arquivos PDF/TIFF";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            panelLeft.Controls.Add(lblArquivos);
            panelLeft.Controls.Add(btnSelecionarArquivo);
            panelLeft.Controls.Add(btnIniciarOCR);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new System.Drawing.Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(10);
            panelLeft.Size = new System.Drawing.Size(234, 720);
            panelLeft.TabIndex = 1;
            // 
            // lblArquivos
            // 
            lblArquivos.AutoSize = true;
            lblArquivos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblArquivos.Location = new System.Drawing.Point(10, 10);
            lblArquivos.Name = "lblArquivos";
            lblArquivos.Size = new System.Drawing.Size(91, 19);
            lblArquivos.TabIndex = 0;
            lblArquivos.Text = "Importação:";
            // 
            // btnSelecionarArquivo
            // 
            btnSelecionarArquivo.FlatStyle = FlatStyle.Flat;
            btnSelecionarArquivo.Location = new System.Drawing.Point(10, 45);
            btnSelecionarArquivo.Name = "btnSelecionarArquivo";
            btnSelecionarArquivo.Size = new System.Drawing.Size(200, 45);
            btnSelecionarArquivo.TabIndex = 1;
            btnSelecionarArquivo.Text = "Selecionar Arquivos";
            btnSelecionarArquivo.Click += btnSelecionarArquivo_Click;
            // 
            // btnIniciarOCR
            // 
            btnIniciarOCR.FlatStyle = FlatStyle.Flat;
            btnIniciarOCR.Location = new System.Drawing.Point(10, 100);
            btnIniciarOCR.Name = "btnIniciarOCR";
            btnIniciarOCR.Size = new System.Drawing.Size(200, 45);
            btnIniciarOCR.TabIndex = 2;
            btnIniciarOCR.Text = "Iniciar OCR";
            btnIniciarOCR.Click += btnIniciarOCR_Click;
            // 
            // txtResultado
            // 
            txtResultado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtResultado.BackColor = System.Drawing.Color.White;
            txtResultado.BorderStyle = BorderStyle.FixedSingle;
            txtResultado.Font = new System.Drawing.Font("Consolas", 10F);
            txtResultado.Location = new System.Drawing.Point(250, 60);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.ScrollBars = ScrollBars.Both;
            txtResultado.Size = new System.Drawing.Size(830, 600);
            txtResultado.TabIndex = 2;
            txtResultado.WordWrap = false;
            txtResultado.TextChanged += txtResultado_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(250, 670);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(139, 19);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: Aguardando...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 720);
            Controls.Add(panelHeader);
            Controls.Add(panelLeft);
            Controls.Add(txtResultado);
            Controls.Add(lblStatus);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            MinimumSize = new System.Drawing.Size(900, 500);
            Name = "Form1";
            Text = "OCR com ImageMagick e Tesseract";
            Load += Form1_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
