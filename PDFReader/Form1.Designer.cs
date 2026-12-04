namespace PDFReader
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
            lblFolder = new Label();
            txtFolder = new TextBox();
            btnBrowse = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            cbPDFOnly = new CheckBox();
            listFolder = new ListBox();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            btnOCR = new Button();
            rtbOcrText = new RichTextBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // lblFolder
            // 
            lblFolder.AutoSize = true;
            lblFolder.Location = new Point(3, 0);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(43, 15);
            lblFolder.TabIndex = 0;
            lblFolder.Text = "Folder:";
            // 
            // txtFolder
            // 
            txtFolder.Enabled = false;
            txtFolder.Location = new Point(117, 3);
            txtFolder.Name = "txtFolder";
            txtFolder.Size = new Size(744, 23);
            txtFolder.TabIndex = 1;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(867, 3);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(93, 23);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.2530117F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.74699F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 83F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 167F));
            tableLayoutPanel1.Controls.Add(cbPDFOnly, 3, 0);
            tableLayoutPanel1.Controls.Add(btnOCR, 4, 0);
            tableLayoutPanel1.Controls.Add(lblFolder, 0, 0);
            tableLayoutPanel1.Controls.Add(txtFolder, 1, 0);
            tableLayoutPanel1.Controls.Add(btnBrowse, 2, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1221, 37);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // cbPDFOnly
            // 
            cbPDFOnly.AutoSize = true;
            cbPDFOnly.Location = new Point(973, 3);
            cbPDFOnly.Name = "cbPDFOnly";
            cbPDFOnly.Size = new Size(75, 19);
            cbPDFOnly.TabIndex = 6;
            cbPDFOnly.Text = "PDF Only";
            cbPDFOnly.UseVisualStyleBackColor = true;
            cbPDFOnly.CheckedChanged += cbPDFOnly_CheckedChanged;
            // 
            // listFolder
            // 
            listFolder.Enabled = false;
            listFolder.FormattingEnabled = true;
            listFolder.Location = new Point(12, 55);
            listFolder.Name = "listFolder";
            listFolder.Size = new Size(256, 754);
            listFolder.TabIndex = 5;
            listFolder.SelectedIndexChanged += listFolder_SelectedIndexChanged;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(274, 55);
            webView21.Name = "webView21";
            webView21.Size = new Size(501, 754);
            webView21.TabIndex = 6;
            webView21.ZoomFactor = 1D;
            // 
            // btnOCR
            // 
            btnOCR.Location = new Point(1056, 3);
            btnOCR.Name = "btnOCR";
            btnOCR.Size = new Size(162, 31);
            btnOCR.TabIndex = 7;
            btnOCR.Text = "OCR";
            btnOCR.UseVisualStyleBackColor = true;
            btnOCR.Click += btnOCR_Click;
            // 
            // rtbOcrText
            // 
            rtbOcrText.Location = new Point(781, 55);
            rtbOcrText.Name = "rtbOcrText";
            rtbOcrText.Size = new Size(452, 754);
            rtbOcrText.TabIndex = 8;
            rtbOcrText.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 826);
            Controls.Add(rtbOcrText);
            Controls.Add(webView21);
            Controls.Add(listFolder);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "PDF Viewer W/ OCR";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblFolder;
        private TextBox txtFolder;
        private Button btnBrowse;
        private TableLayoutPanel tableLayoutPanel1;
        private ListBox listFolder;
        private CheckBox cbPDFOnly;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private Button btnOCR;
        private RichTextBox rtbOcrText;
    }
}
