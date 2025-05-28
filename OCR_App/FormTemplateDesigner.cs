using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace OCR_App
{
    public partial class FormTemplateDesigner : Form
    {

        private List<OcrZone> zones = new List<OcrZone>();
        private Point startPoint;
        private Rectangle currentRect;
        private bool isDrawing = false;
        private string loadedImagePath = "";
        public FormTemplateDesigner(string imagePath)
        {
            InitializeComponent();
            pictureBoxTemplate.SizeMode = PictureBoxSizeMode.Zoom;

            comboBoxFieldName.Items.AddRange(new string[] { "SupplierName", "MilkIn", "CustomerName", "MilkOut" });

            loadedImagePath = imagePath;
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                pictureBoxTemplate.Image = Image.FromFile(imagePath);
                FinalImagePath = imagePath;
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            numericUpDownRows.Value = 2; // or any sensible default
            buttonGenerateFields.PerformClick();

        }
        public string FinalImagePath { get; private set; }


        private void buttonLoadImage_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                loadedImagePath = ofd.FileName;
                FinalImagePath = loadedImagePath;
                pictureBoxTemplate.Image = Image.FromFile(loadedImagePath);
            }

        }

        private void buttonSaveZones_Click_1(object sender, EventArgs e)
        {
            if (zones.Count == 0)
            {
                MessageBox.Show("No zones defined.");
                return;
            }

            // Save zones
            string json = JsonConvert.SerializeObject(zones, Formatting.Indented);
            File.WriteAllText("zones.json", json);

            // Save current image name to image_metadata.json
            if (!string.IsNullOrEmpty(loadedImagePath))
            {
                string imageId = Path.GetFileName(loadedImagePath).ToLowerInvariant();
                File.WriteAllText("image_metadata.json", JsonConvert.SerializeObject(new { ImageId = imageId }));

                // ✅ Save actual full image path to a .txt file
                File.WriteAllText("last_image_path.txt", loadedImagePath);
            }


            MessageBox.Show("Zones saved successfully.");
            this.DialogResult = DialogResult.OK; // Close designer and notify Form1
            this.Close();
        }

        private void pictureBoxTemplate_Paint_1(object sender, PaintEventArgs e)
        {
            foreach (var zone in zones)
            {
                e.Graphics.DrawRectangle(Pens.Red, zone.Bounds);
                e.Graphics.DrawString(zone.FieldName, this.Font, Brushes.Red, zone.Bounds.Location);
            }

            if (currentRect != Rectangle.Empty)
            {
                e.Graphics.DrawRectangle(Pens.Blue, currentRect);
            }
        }

        private void pictureBoxTemplate_MouseUp_1(object sender, MouseEventArgs e)
        {
            isDrawing = false;

            if (comboBoxFieldName.SelectedItem == null)
            {
                MessageBox.Show("Please select a field name first.");
                return;
            }

            string fieldName = comboBoxFieldName.SelectedItem.ToString();
            zones.Add(new OcrZone(fieldName, currentRect.X, currentRect.Y, currentRect.Width, currentRect.Height));
            listBoxZones.Items.Add($"{fieldName}: {currentRect}");
            currentRect = Rectangle.Empty;
            pictureBoxTemplate.Invalidate();
        }

        private void pictureBoxTemplate_MouseMove_1(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentRect = new Rectangle(
                    Math.Min(startPoint.X, e.X),
                    Math.Min(startPoint.Y, e.Y),
                    Math.Abs(startPoint.X - e.X),
                    Math.Abs(startPoint.Y - e.Y)
                );
                pictureBoxTemplate.Invalidate(); // Redraw
            }
        }

        private void pictureBoxTemplate_MouseDown_1(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = e.Location;
        }

        private void btnZoneClear_Click(object sender, EventArgs e)
        {
            zones.Clear();
            listBoxZones.Items.Clear();
            pictureBoxTemplate.Invalidate();
        }

        private void buttonGenerateFields_Click(object sender, EventArgs e)
        {
            comboBoxFieldName.Items.Clear(); // Clear any old items

            int numRows = (int)numericUpDownRows.Value;
            string[] baseFields = { "SupplierName", "MilkIn", "CustomerName", "MilkOut" };

            for (int row = 1; row <= numRows; row++)
            {
                foreach (var field in baseFields)
                {
                    comboBoxFieldName.Items.Add($"{field}_Row{row}");
                }
            }

            //MessageBox.Show($"Added fields for {numRows} rows.", "Fields Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
