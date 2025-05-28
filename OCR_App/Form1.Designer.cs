namespace OCR_App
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
            this.pictureBoxImage = new System.Windows.Forms.PictureBox();
            this.buttonSelectImage = new System.Windows.Forms.Button();
            this.buttonRunOcr = new System.Windows.Forms.Button();
            this.textBoxRawOutput = new System.Windows.Forms.TextBox();
            this.dataGridViewOCR = new System.Windows.Forms.DataGridView();
            this.SuppliersName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.splitContainerOutput = new System.Windows.Forms.SplitContainer();
            this.btnEditZones = new System.Windows.Forms.Button();
            this.textBoxDebugRawOCR = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOCR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.flowLayoutPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerOutput)).BeginInit();
            this.splitContainerOutput.Panel1.SuspendLayout();
            this.splitContainerOutput.Panel2.SuspendLayout();
            this.splitContainerOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxImage
            // 
            this.pictureBoxImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxImage.Name = "pictureBoxImage";
            this.pictureBoxImage.Size = new System.Drawing.Size(266, 450);
            this.pictureBoxImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxImage.TabIndex = 0;
            this.pictureBoxImage.TabStop = false;
            // 
            // buttonSelectImage
            // 
            this.buttonSelectImage.Location = new System.Drawing.Point(3, 3);
            this.buttonSelectImage.Name = "buttonSelectImage";
            this.buttonSelectImage.Size = new System.Drawing.Size(132, 28);
            this.buttonSelectImage.TabIndex = 1;
            this.buttonSelectImage.Text = "Select Image";
            this.buttonSelectImage.UseVisualStyleBackColor = true;
            this.buttonSelectImage.Click += new System.EventHandler(this.buttonSelectImage_Click);
            // 
            // buttonRunOcr
            // 
            this.buttonRunOcr.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRunOcr.Location = new System.Drawing.Point(141, 3);
            this.buttonRunOcr.Name = "buttonRunOcr";
            this.buttonRunOcr.Size = new System.Drawing.Size(120, 28);
            this.buttonRunOcr.TabIndex = 2;
            this.buttonRunOcr.Text = "Scan Document";
            this.buttonRunOcr.UseVisualStyleBackColor = true;
            this.buttonRunOcr.Click += new System.EventHandler(this.buttonRunOcr_Click);
            // 
            // textBoxRawOutput
            // 
            this.textBoxRawOutput.Location = new System.Drawing.Point(0, 0);
            this.textBoxRawOutput.Multiline = true;
            this.textBoxRawOutput.Name = "textBoxRawOutput";
            this.textBoxRawOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxRawOutput.Size = new System.Drawing.Size(176, 213);
            this.textBoxRawOutput.TabIndex = 3;
            // 
            // dataGridViewOCR
            // 
            this.dataGridViewOCR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOCR.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SuppliersName});
            this.dataGridViewOCR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOCR.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewOCR.Name = "dataGridViewOCR";
            this.dataGridViewOCR.RowHeadersWidth = 51;
            this.dataGridViewOCR.RowTemplate.Height = 25;
            this.dataGridViewOCR.Size = new System.Drawing.Size(350, 450);
            this.dataGridViewOCR.TabIndex = 4;
            this.dataGridViewOCR.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOCR_CellContentClick);
            // 
            // SuppliersName
            // 
            this.SuppliersName.HeaderText = "Suppliers ";
            this.SuppliersName.MinimumWidth = 6;
            this.SuppliersName.Name = "SuppliersName";
            this.SuppliersName.Width = 125;
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.flowLayoutPanelButtons);
            this.splitContainerMain.Panel1.Controls.Add(this.pictureBoxImage);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.splitContainerOutput);
            this.splitContainerMain.Size = new System.Drawing.Size(800, 450);
            this.splitContainerMain.SplitterDistance = 266;
            this.splitContainerMain.TabIndex = 5;
            // 
            // flowLayoutPanelButtons
            // 
            this.flowLayoutPanelButtons.Controls.Add(this.buttonSelectImage);
            this.flowLayoutPanelButtons.Controls.Add(this.buttonRunOcr);
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanelButtons.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Size = new System.Drawing.Size(266, 36);
            this.flowLayoutPanelButtons.TabIndex = 1;
            // 
            // splitContainerOutput
            // 
            this.splitContainerOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerOutput.Location = new System.Drawing.Point(0, 0);
            this.splitContainerOutput.Name = "splitContainerOutput";
            // 
            // splitContainerOutput.Panel1
            // 
            this.splitContainerOutput.Panel1.Controls.Add(this.btnEditZones);
            this.splitContainerOutput.Panel1.Controls.Add(this.textBoxDebugRawOCR);
            this.splitContainerOutput.Panel1.Controls.Add(this.textBoxRawOutput);
            // 
            // splitContainerOutput.Panel2
            // 
            this.splitContainerOutput.Panel2.Controls.Add(this.dataGridViewOCR);
            this.splitContainerOutput.Size = new System.Drawing.Size(530, 450);
            this.splitContainerOutput.SplitterDistance = 176;
            this.splitContainerOutput.TabIndex = 0;
            // 
            // btnEditZones
            // 
            this.btnEditZones.Location = new System.Drawing.Point(31, 229);
            this.btnEditZones.Name = "btnEditZones";
            this.btnEditZones.Size = new System.Drawing.Size(106, 23);
            this.btnEditZones.TabIndex = 5;
            this.btnEditZones.Text = "Edit Zones";
            this.btnEditZones.UseVisualStyleBackColor = true;
            this.btnEditZones.Click += new System.EventHandler(this.btnEditZones_Click);
            // 
            // textBoxDebugRawOCR
            // 
            this.textBoxDebugRawOCR.Location = new System.Drawing.Point(0, 271);
            this.textBoxDebugRawOCR.Multiline = true;
            this.textBoxDebugRawOCR.Name = "textBoxDebugRawOCR";
            this.textBoxDebugRawOCR.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDebugRawOCR.Size = new System.Drawing.Size(176, 179);
            this.textBoxDebugRawOCR.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainerMain);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOCR)).EndInit();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.flowLayoutPanelButtons.ResumeLayout(false);
            this.splitContainerOutput.Panel1.ResumeLayout(false);
            this.splitContainerOutput.Panel1.PerformLayout();
            this.splitContainerOutput.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerOutput)).EndInit();
            this.splitContainerOutput.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxImage;
        private System.Windows.Forms.Button buttonSelectImage;
        private System.Windows.Forms.Button buttonRunOcr;
        private System.Windows.Forms.TextBox textBoxRawOutput;
        private System.Windows.Forms.DataGridView dataGridViewOCR;
        private System.Windows.Forms.DataGridViewTextBoxColumn SuppliersName;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.SplitContainer splitContainerOutput;
        private System.Windows.Forms.TextBox textBoxDebugRawOCR;
        private System.Windows.Forms.Button btnEditZones;
    }
}

