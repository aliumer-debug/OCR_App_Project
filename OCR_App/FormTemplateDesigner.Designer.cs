namespace OCR_App
{
    partial class FormTemplateDesigner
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
            this.buttonLoadImage = new System.Windows.Forms.Button();
            this.buttonSaveZones = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonGenerateFields = new System.Windows.Forms.Button();
            this.lblRows = new System.Windows.Forms.Label();
            this.numericUpDownRows = new System.Windows.Forms.NumericUpDown();
            this.btnZoneClear = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxFieldName = new System.Windows.Forms.ComboBox();
            this.listBoxZones = new System.Windows.Forms.ListBox();
            this.pictureBoxTemplate = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTemplate)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonLoadImage
            // 
            this.buttonLoadImage.Location = new System.Drawing.Point(24, 39);
            this.buttonLoadImage.Name = "buttonLoadImage";
            this.buttonLoadImage.Size = new System.Drawing.Size(75, 23);
            this.buttonLoadImage.TabIndex = 0;
            this.buttonLoadImage.Text = "Image";
            this.buttonLoadImage.UseVisualStyleBackColor = true;
            this.buttonLoadImage.Click += new System.EventHandler(this.buttonLoadImage_Click_1);
            // 
            // buttonSaveZones
            // 
            this.buttonSaveZones.Location = new System.Drawing.Point(24, 10);
            this.buttonSaveZones.Name = "buttonSaveZones";
            this.buttonSaveZones.Size = new System.Drawing.Size(75, 23);
            this.buttonSaveZones.TabIndex = 1;
            this.buttonSaveZones.Text = "Save";
            this.buttonSaveZones.UseVisualStyleBackColor = true;
            this.buttonSaveZones.Click += new System.EventHandler(this.buttonSaveZones_Click_1);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.buttonGenerateFields);
            this.panel1.Controls.Add(this.lblRows);
            this.panel1.Controls.Add(this.numericUpDownRows);
            this.panel1.Controls.Add(this.btnZoneClear);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.comboBoxFieldName);
            this.panel1.Controls.Add(this.listBoxZones);
            this.panel1.Controls.Add(this.buttonSaveZones);
            this.panel1.Controls.Add(this.buttonLoadImage);
            this.panel1.Location = new System.Drawing.Point(214, 447);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(828, 129);
            this.panel1.TabIndex = 2;
            // 
            // buttonGenerateFields
            // 
            this.buttonGenerateFields.Location = new System.Drawing.Point(589, 85);
            this.buttonGenerateFields.Name = "buttonGenerateFields";
            this.buttonGenerateFields.Size = new System.Drawing.Size(115, 23);
            this.buttonGenerateFields.TabIndex = 10;
            this.buttonGenerateFields.Text = "Generate Fields";
            this.buttonGenerateFields.UseVisualStyleBackColor = true;
            this.buttonGenerateFields.Click += new System.EventHandler(this.buttonGenerateFields_Click);
            // 
            // lblRows
            // 
            this.lblRows.AutoSize = true;
            this.lblRows.Location = new System.Drawing.Point(534, 66);
            this.lblRows.Name = "lblRows";
            this.lblRows.Size = new System.Drawing.Size(100, 16);
            this.lblRows.TabIndex = 9;
            this.lblRows.Text = "Generate Rows";
            // 
            // numericUpDownRows
            // 
            this.numericUpDownRows.Location = new System.Drawing.Point(537, 85);
            this.numericUpDownRows.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDownRows.Name = "numericUpDownRows";
            this.numericUpDownRows.Size = new System.Drawing.Size(46, 22);
            this.numericUpDownRows.TabIndex = 8;
            // 
            // btnZoneClear
            // 
            this.btnZoneClear.Location = new System.Drawing.Point(24, 68);
            this.btnZoneClear.Name = "btnZoneClear";
            this.btnZoneClear.Size = new System.Drawing.Size(75, 23);
            this.btnZoneClear.TabIndex = 7;
            this.btnZoneClear.Text = "Clear";
            this.btnZoneClear.UseVisualStyleBackColor = true;
            this.btnZoneClear.Click += new System.EventHandler(this.btnZoneClear_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(535, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Select:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(120, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Cordinates";
            // 
            // comboBoxFieldName
            // 
            this.comboBoxFieldName.FormattingEnabled = true;
            this.comboBoxFieldName.Location = new System.Drawing.Point(537, 25);
            this.comboBoxFieldName.Name = "comboBoxFieldName";
            this.comboBoxFieldName.Size = new System.Drawing.Size(155, 24);
            this.comboBoxFieldName.TabIndex = 4;
            // 
            // listBoxZones
            // 
            this.listBoxZones.FormattingEnabled = true;
            this.listBoxZones.ItemHeight = 16;
            this.listBoxZones.Location = new System.Drawing.Point(123, 24);
            this.listBoxZones.Name = "listBoxZones";
            this.listBoxZones.Size = new System.Drawing.Size(375, 84);
            this.listBoxZones.TabIndex = 3;
            // 
            // pictureBoxTemplate
            // 
            this.pictureBoxTemplate.Cursor = System.Windows.Forms.Cursors.Cross;
            this.pictureBoxTemplate.Location = new System.Drawing.Point(13, 12);
            this.pictureBoxTemplate.Name = "pictureBoxTemplate";
            this.pictureBoxTemplate.Size = new System.Drawing.Size(1029, 429);
            this.pictureBoxTemplate.TabIndex = 3;
            this.pictureBoxTemplate.TabStop = false;
            this.pictureBoxTemplate.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxTemplate_Paint_1);
            this.pictureBoxTemplate.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxTemplate_MouseDown_1);
            this.pictureBoxTemplate.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBoxTemplate_MouseMove_1);
            this.pictureBoxTemplate.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxTemplate_MouseUp_1);
            // 
            // FormTemplateDesigner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 588);
            this.Controls.Add(this.pictureBoxTemplate);
            this.Controls.Add(this.panel1);
            this.Name = "FormTemplateDesigner";
            this.Text = "s";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTemplate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonLoadImage;
        private System.Windows.Forms.Button buttonSaveZones;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox listBoxZones;
        private System.Windows.Forms.PictureBox pictureBoxTemplate;
        private System.Windows.Forms.ComboBox comboBoxFieldName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnZoneClear;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonGenerateFields;
        private System.Windows.Forms.Label lblRows;
        private System.Windows.Forms.NumericUpDown numericUpDownRows;
    }
}