using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel; // For BindingList
using System.Data;
using System.Diagnostics; // Needed for Process
using System.Drawing; // Needed for Rectangle
using System.IO; // Needed for File operations
using System.Linq; // Needed for LINQ extensions (modern .NET)
using System.Text; // Needed for StringBuilder
using System.Text.RegularExpressions; // Needed for Regex
using System.Windows.Forms;
using System.Xml.Linq; // Needed for parsing HOCR XML (modern .NET)


namespace OCR_App
{



    public partial class Form1 : Form
    {

       

        public Form1()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            SetupDataGridViewColumns();
            LoadZonesFromJson();



        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            SetupDataGridViewColumns();
        }
        private string _currentImagePath = string.Empty; // To store the path of the selected image

        // --- Zone Definitions ---
        // !!! IMPORTANT: YOU WILL NEED TO ADJUST THESE COORDINATES FOR YOUR SPECIFIC IMAGE !!!
        // How to find coordinates for your image (D:\Screenshot.jpg or your new image):
        // 1. Open your image in MS Paint (or another simple image editor).
        // 2. Look at the bottom-left corner of Paint's status bar. It shows X,Y coordinates as you move your mouse.
        // 3. To get Width and Height: Select the area of your desired field, and Paint will show its dimensions (W x H) in the status bar.
        //
        // Example zones for ONE row (these are placeholders and will *not* work for your image without adjustment):
        // For multiple rows, you'll need to define zones for each record.
        // E.g., if you have 2 records, you'd define 8 zones (4 fields * 2 records).
        // Or, if rows are consistent, you might define one row's zones and then calculate for subsequent rows by adding a fixed Y offset.
        private List<OcrZone> _ocrZones = new List<OcrZone>
        {
            // --- Record 1 (First data row) ---
            // Coordinates for the fields in the first row of data (Y-coordinate around 92)
            // FieldName       X     Y   Width  Height
            new OcrZone("SupplierName", 600, 92, 160, 25), // For "کام ران ناگوری" (approx. 600 to 760, 92 to 117)
            new OcrZone("MilkIn",       765, 92,  70, 25), // For "03-" or "03-00" (approx. 765 to 835, 92 to 117)
            new OcrZone("CustomerName", 380, 92, 210, 25), // For "GDF2 امم چم" (approx. 380 to 590, 92 to 117)
            new OcrZone("MilkOut",      290, 92,  80, 25), // For "30" or "08-00" (approx. 290 to 370, 92 to 117)

            // --- Record 2 (Second data row) ---
            // Coordinates for the fields in the second row of data (Y-coordinate around 130)
            // We assume a consistent vertical offset from the first row.
            // FieldName       X     Y   Width  Height
            new OcrZone("SupplierName", 600, 130, 160, 25), // For "کام ران ناگوری" (approx. 600 to 760, 130 to 155)
            new OcrZone("MilkIn",       765, 130,  70, 25), // For "14-03" (approx. 765 to 835, 130 to 155)
            new OcrZone("CustomerName", 380, 130, 210, 25), // For "GDF3 JoS—" (approx. 380 to 590, 130 to 155)
            new OcrZone("MilkOut",      290, 130,  80, 25)  // For "oy." or "08-00" (approx. 290 to 370, 130 to 155)
        };

        // --- DataGridView Column Setup ---
        private void SetupDataGridViewColumns()
        {
            dataGridViewOCR.Columns.Clear(); // Clear any default columns
            dataGridViewOCR.AutoGenerateColumns = false; // We'll define columns manually

            // Add columns to the DataGridView
            dataGridViewOCR.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ColSupplierName", HeaderText = "Supplier Name", DataPropertyName = "SupplierName", Width = 180 });
            dataGridViewOCR.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ColMilkIn", HeaderText = "Milk In", DataPropertyName = "MilkIn", Width = 80 });
            dataGridViewOCR.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ColCustomerName", HeaderText = "Customer Name", DataPropertyName = "CustomerName", Width = 180 });
            dataGridViewOCR.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ColMilkOut", HeaderText = "Milk Out", DataPropertyName = "MilkOut", Width = 80 });
            dataGridViewOCR.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ColParsingInfo", HeaderText = "Parsing Info", DataPropertyName = "ParsingInfo", Width = 250 });

            dataGridViewOCR.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Adjust column widths automatically
            dataGridViewOCR.AllowUserToAddRows = false; // Prevent empty last row
            dataGridViewOCR.ReadOnly = true; // Make it read-only
        }

        private void buttonRunOcr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentImagePath) || !File.Exists(_currentImagePath))
            {
                MessageBox.Show("Please select an image first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            textBoxDebugRawOCR.Text = GetTextOnlyFromImage(_currentImagePath); // or whatever your image path variable is


            // --- Configuration ---

            string tesseractPath = @"C:\Program Files\Tesseract-OCR\tesseract.exe"; // Assuming Tesseract is in PATH
            string language = "eng+urd"; // English and Urdu

            // --- Check if Tesseract executable exists ---
            if (!IsTesseractInPath(tesseractPath))
            {
                MessageBox.Show("Tesseract executable not found. Please ensure it's installed and in your system PATH, or specify its full path if custom.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Run Tesseract to get HOCR output
            //SKIP IMAGE PROCESSING FOR TESTING
            //string preprocessedImage = PreprocessImage(_currentImagePath);
            string hocrOutput = RunTesseract(_currentImagePath, tesseractPath, language);


            textBoxRawOutput.Text = hocrOutput; // Show HOCR in raw output for debugging

            // Parse HOCR and populate grid
            ParseHocrAndPopulateGrid(hocrOutput);
        }

        // --- Helper to check if Tesseract is in system PATH ---
        private bool IsTesseractInPath(string tesseractExeName)
        {
            // Check if full path is provided and exists
            if (File.Exists(tesseractExeName)) return true;

            // Check system PATH
            ProcessStartInfo procStartInfo = new ProcessStartInfo("cmd", "/c where " + tesseractExeName);
            procStartInfo.RedirectStandardOutput = true;
            procStartInfo.UseShellExecute = false;
            procStartInfo.CreateNoWindow = true;

            using (Process process = new Process())
            {
                process.StartInfo = procStartInfo;
                process.Start();
                string result = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                return result.Contains(tesseractExeName);
            }
        }

        private void buttonSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _currentImagePath = openFileDialog.FileName;
                    pictureBoxImage.Image = Image.FromFile(_currentImagePath);
                    _currentImagePath = PreprocessImage(_currentImagePath);
                    string currentImageId = GetImageId(_currentImagePath);
                    string savedImageId = null;

                    if (File.Exists("image_metadata.json"))
                    {
                        var metadata = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText("image_metadata.json"));
                        savedImageId = (string)metadata.ImageId;
                    }

                    if (!File.Exists("zones.json") || savedImageId != currentImageId)
                    {
                        // New image or no zones exist
                        DialogResult result = MessageBox.Show("This image is new or zones are missing. Do you want to define new zones?", "New Image Detected", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            using (FormTemplateDesigner designer = new FormTemplateDesigner(_currentImagePath)) // Pass image
                            {
                                var dlgResult = designer.ShowDialog();
                                if (dlgResult == DialogResult.OK)
                                {
                                    LoadZonesFromJson();
                                    pictureBoxImage.Image = Image.FromFile(_currentImagePath); // Reload after zones
                                }
                            }
                        }
                    }
                    else
                    {
                        LoadZonesFromJson(); // Load zones directly
                    }
                }
            }
        }

        // --- Runs Tesseract to generate HOCR output ---
        public string RunTesseract(string imagePath, string tesseractPath, string language)
        {
            string outputHocrPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()); // Use a unique temp file
            string outputFilePath = outputHocrPath + ".hocr"; // Tesseract generates .hocr for HOCR output

            // Arguments: "imagePath" "output_prefix" -l lang hocr
            // The 'hocr' argument tells Tesseract to produce HOCR output.
            string args = string.Format("\"{0}\" \"{1}\" -l {2} --psm 11 --oem 1 hocr", imagePath, outputHocrPath, language);

            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = tesseractPath;
            info.Arguments = args;
            info.UseShellExecute = false;
            info.CreateNoWindow = true;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;

            StringBuilder processError = new StringBuilder();

            try
            {
                Process p = new Process();
                p.StartInfo = info;

                // Capture error output for debugging
                p.ErrorDataReceived += (sender, e) => { if (!string.IsNullOrEmpty(e.Data)) processError.AppendLine(e.Data); };

                p.Start();
                p.BeginErrorReadLine(); // Start reading error stream
                p.WaitForExit();

                // Read result from the HOCR output file
                if (File.Exists(outputFilePath))
                {
                    string hocrContent = File.ReadAllText(outputFilePath);
                    File.Delete(outputFilePath); // Clean up temp file
                    return hocrContent;
                }
                else
                {
                    return "Tesseract HOCR output file not found. Error: " + processError.ToString();
                }

            }
            catch (Exception ex)
            {
                return "Error running Tesseract: " + ex.Message + "\n" + processError.ToString();
            }
        }


        // --- Parses HOCR output and populates the grid based on zones ---
        //private void ParseHocrAndPopulateGrid(string hocrOutput)
        //{
        //    // Clear previous data
        //    dataGridViewOCR.DataSource = null; // Unbind data source
        //    dataGridViewOCR.Rows.Clear(); // Clear rows
        //    SetupDataGridViewColumns(); // Re-setup columns to be safe

        //    BindingList<MilkRecord> parsedRecords = new BindingList<MilkRecord>(); // Use BindingList for easy DataGridView binding

        //    try
        //    {
        //        // Parse the HOCR XML
        //        XDocument hocrDoc = XDocument.Parse(hocrOutput);

        //        // Namespace for hOCR elements (standard for HOCR)
        //        XNamespace xhtml = "http://www.w3.org/1999/xhtml";

        //        // For multi-row documents, we need to iterate through lines/paragraphs or define row zones.
        //        // For simplicity, we'll assume one record per set of zones.
        //        // If you have multiple logical records on the page, you'd extend _ocrZones list accordingly
        //        // (e.g., _ocrZones["SupplierName_R1"], _ocrZones["SupplierName_R2"], etc.)
        //        // And then loop through these sets.

        //        // A simple approach for multiple rows: Group words by their approximate Y-coordinate to form "lines"
        //        // This is a heuristic and might need adjustment based on document layout.
        //        var lines = hocrDoc.Descendants(xhtml + "span")
        //                           .Where(span => (string)span.Attribute("class") == "ocr_line")
        //                           .OrderBy(line => GetBboxY1(line)); // Sort lines by their top Y-coordinate

        //        foreach (var ocrLine in lines)
        //        {
        //            MilkRecord currentRecord = new MilkRecord();
        //            // Initialize all fields to "{cant detect}" by default (already done in MilkRecord constructor)
        //            // If your zones are per-record, you'll have specific zone names like SupplierName_R1, SupplierName_R2 etc.
        //            // This example assumes you have one set of _ocrZones for one conceptual record,
        //            // and words are matched to these zones. For multiple records, you'd repeat the
        //            // zone matching for each `ocr_line` or `ocr_par` that represents a new record.

        //            // Collect all words from the current line
        //            var wordsInLine = ocrLine.Descendants(xhtml + "span")
        //                                     .Where(span => (string)span.Attribute("class") == "ocr_word");

        //            // Create a temporary dictionary to build field content for this record
        //            Dictionary<string, StringBuilder> tempFieldContents = new Dictionary<string, StringBuilder>();
        //            foreach (OcrZone zone in _ocrZones) // Use all defined zones
        //            {
        //                tempFieldContents[zone.FieldName] = new StringBuilder();
        //            }

        //            foreach (var wordSpan in wordsInLine)
        //            {
        //                string titleAttr = (string)wordSpan.Attribute("title");
        //                //////////OPTIONAL CODE 
        //                // Skip empty or garbage-looking words
        //                string wordText = CleanOcrText(wordSpan.Value);
        //                if (string.IsNullOrWhiteSpace(wordText) || wordText.Length <= 1)
        //                    continue;
        //                // Skip low-confidence garbage
        //                Regex confRegex = new Regex(@"x_wconf\s+(\d+)");
        //                var confMatch = confRegex.Match(titleAttr);
        //                if (confMatch.Success && int.Parse(confMatch.Groups[1].Value) < 40)
        //                    continue;


        //                //string wordText = CleanOcrText(wordSpan.Value);

        //                if (!string.IsNullOrEmpty(titleAttr))
        //                {
        //                    // Extract bbox coordinates from title attribute (e.g., "bbox 123 45 67 89; x_wconf 95")
        //                    Regex bboxRegex = new Regex(@"bbox\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)");
        //                    Match bboxMatch = bboxRegex.Match(titleAttr);



        //                    if (bboxMatch.Success)
        //                    {
        //                        int x1 = int.Parse(bboxMatch.Groups[1].Value);
        //                        int y1 = int.Parse(bboxMatch.Groups[2].Value);
        //                        int x2 = int.Parse(bboxMatch.Groups[3].Value);
        //                        int y2 = int.Parse(bboxMatch.Groups[4].Value);

        //                        Rectangle wordRect = new Rectangle(x1, y1, x2 - x1, y2 - y1);

        //                        // Check which zone this word falls into
        //                        // Iterate through zones and find if the word's bounding box intersects
        //                        foreach (OcrZone zone in _ocrZones)
        //                        {
        //                            if (zone.Bounds.IntersectsWith(wordRect))
        //                            {
        //                                // Append word to the zone's content
        //                                tempFieldContents[zone.FieldName].Append(wordText).Append(" ");
        //                                break; // Word is assigned to this zone, move to next word
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            // Assign collected text to MilkRecord fields for this line/record
        //            // IMPORTANT: This mapping assumes your _ocrZones have names like "SupplierName_R1", "MilkIn_R1", etc.
        //            // You need to adjust how you identify a full record from your zones.
        //            // For a single record on a page, this would be simpler.
        //            // For multiple records, you'd group relevant zones together.
        //            // Example: If `_ocrZones` contains "SupplierName_R1", "MilkIn_R1", "SupplierName_R2", "MilkIn_R2", etc.
        //            // You'd need a more complex loop here to create multiple MilkRecords.

        //            // A simplified approach for multiple records assuming your zones are ordered by row,
        //            // and we process them in sets for each record.
        //            // This part needs careful thought based on how many records are in your image.
        //            // For now, let's assume one record per set of zones that we process.

        //            // The simplest interpretation for the provided _ocrZones structure:
        //            // If a zone name contains "_R1", we assign to first record, "_R2" to second, etc.
        //            // This would require a more complex structure than just `currentRecord`.

        //            // *** REVISED ZONE TO RECORD ASSIGNMENT ***
        //            // Let's create a list of MilkRecords, and each time we match a zone, we add to the correct record.
        //            // This is still a heuristic but is closer to a real-world multi-record scenario.
        //            // We'll iterate through each set of related zones to create a record.

        //            // This part requires you to group your zones logically in the `_ocrZones` list.
        //            // For example, if you define:
        //            // Zone_R1_SupplierName, Zone_R1_MilkIn, Zone_R1_CustomerName, Zone_R1_MilkOut
        //            // Zone_R2_SupplierName, Zone_R2_MilkIn, Zone_R2_CustomerName, Zone_R2_MilkOut
        //            // ...and so on.

        //            // Let's assume for now that if the line's Y position is roughly within a record's row,
        //            // we'll try to populate that record. This is still quite complex.
        //            // A simpler way for a beginner is to assume ONE complete record per page, or
        //            // group words that are spatially close into one record.

        //            // Given the simple `_ocrZones` definition (flat list), we will just attempt to
        //            // find a record for each *logical row* that Tesseract detects.

        //            // For the given output `کام ران ناگوری 03 — )| GDF2 امم چم`
        //            // and `ںی ]30 GDF3 JoS— |آ(ر oy.`
        //            // These look like two separate rows/records.

        //            // Let's simplify and make sure we create at least one record.
        //            // We need a way to group words into records.
        //            // A very basic way: if words are within a certain Y-range, they belong to the same record.

        //            // Instead of processing `ocr_line` by `ocr_line`, let's just extract all words and then assign.
        //            // This makes the logic more dependent on your defined zones.

        //            // This `ParseHocrAndPopulateGrid` is designed to process words from ALL detected zones
        //            // and assign them to a single `currentRecord`. If you have multiple records in your image,
        //            // you'd need a more advanced grouping mechanism here, perhaps by detecting "rows" based on y-coordinates
        //            // or by ensuring your `_ocrZones` are defined in groups for each record.

        //            // For now, we'll try to find all text for each named zone, regardless of what `ocr_line` it came from.
        //            // This will fill one "master" record. If you have multiple full records,
        //            // the `_ocrZones` structure needs to reflect that (e.g., `_ocrZones` for Row 1, then for Row 2).
        //            // The `currentRecord` will be built by accumulating text from *all* matching zones.

        //            // Let's re-run this logic once more, but now ensure each defined zone in `_ocrZones` gets its content.
        //            // This means `currentRecord` will represent the compilation of text from all defined zones.
        //            // If `_ocrZones` contains zones for multiple conceptual records (e.g. `_ocrZones` has SupplierName_R1 and SupplierName_R2),
        //            // then this approach would merge them into one `MilkRecord`.
        //            // To handle multiple records properly, the `_ocrZones` should be structured for one record's fields,
        //            // and you'd loop through discovered "records" on the page (e.g. `ocr_page` or `ocr_carea` or `ocr_line` sections).

        //            // For simplicity and beginner level, let's create a *single* `MilkRecord` for this pass,
        //            // and you should define zones that collectively represent *one* logical record.
        //            // If you have multiple records, you'd call this function multiple times with filtered word lists,
        //            // or use a smarter grouping.

        //            // For your image (Screenshot.png), it has two lines that are likely two records.
        //            // So, my _ocrZones should be structured as {SupplierName_R1, MilkIn_R1, ..., SupplierName_R2, MilkIn_R2, ...}
        //            // and then we'd need to create two MilkRecord objects.

        //            // This loop will create ONE MilkRecord per "line" as detected by Tesseract.
        //            // This is a common heuristic for table-like data without full spatial analysis.

        //            MilkRecord recordForThisLine = new MilkRecord();
        //            // Initialize with default "{cant detect}"
        //            recordForThisLine.SupplierName = "{cant detect}";
        //            recordForThisLine.MilkIn = "{cant detect}";
        //            recordForThisLine.CustomerName = "{cant detect}";
        //            recordForThisLine.MilkOut = "{cant detect}";

        //            // Get all words in the current line
        //            var wordsInCurrentLine = ocrLine.Descendants(xhtml + "span")
        //                                             .Where(span => (string)span.Attribute("class") == "ocr_word");

        //            // Temporary storage for field values detected in this line
        //            Dictionary<string, StringBuilder> fieldsInLine = new Dictionary<string, StringBuilder>();
        //            foreach (var zone in _ocrZones)
        //            {
        //                fieldsInLine[zone.FieldName] = new StringBuilder();
        //            }

        //            foreach (var wordSpan in wordsInCurrentLine)
        //            {
        //                string titleAttr = (string)wordSpan.Attribute("title");
        //                string wordText = wordSpan.Value;

        //                if (!string.IsNullOrEmpty(titleAttr))
        //                {
        //                    Regex bboxRegex = new Regex(@"bbox\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)");
        //                    Match bboxMatch = bboxRegex.Match(titleAttr);

        //                    if (bboxMatch.Success)
        //                    {
        //                        int x1 = int.Parse(bboxMatch.Groups[1].Value);
        //                        int y1 = int.Parse(bboxMatch.Groups[2].Value);
        //                        int x2 = int.Parse(bboxMatch.Groups[3].Value);
        //                        int y2 = int.Parse(bboxMatch.Groups[4].Value);
        //                        Rectangle wordRect = new Rectangle(x1, y1, x2 - x1, y2 - y1);

        //                        // Check if this word falls into any defined zone for this line/record
        //                        // A crucial refinement: if you have zones like SupplierName_R1, SupplierName_R2 etc.
        //                        // you need to determine which 'logical record' the current line belongs to.
        //                        // This is hard without more sophisticated row detection.

        //                        // For a beginner, the easiest is to assume:
        //                        // 1. Either there's only one record on the page, OR
        //                        // 2. Words are matched to ANY of the predefined zones, and then we try to group them.
        //                        // Let's simplify and make sure each defined zone gets text IF PRESENT IN THE LINE.

        //                        foreach (OcrZone zone in _ocrZones)
        //                        {
        //                            if (zone.Bounds.IntersectsWith(wordRect))
        //                            {
        //                                fieldsInLine[zone.FieldName].Append(wordText).Append(" ");
        //                                break; // Assign word to the first zone it intersects
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            // Now, try to map the collected `fieldsInLine` content to the `MilkRecord` object.
        //            // This mapping needs to be specific.
        //            // Example: If `fieldsInLine` has "SupplierName_R1" and "SupplierName_R2",
        //            // which one belongs to `recordForThisLine`? This is the core problem.

        //            // For now, let's just make one record per line of OCR output, and try to fill it.
        //            // This means `_ocrZones` should be just the *field names* (e.g. SupplierName, MilkIn)
        //            // and we check against *all* zones for the current line's words.
        //            // This will lead to potentially incorrect assignments if zones for different rows overlap.

        //            // The most robust way for multiple records (if the image has them) is to define zones for EACH record,
        //            // then iterate through _ocrZones in batches (e.g., first 4 for Record 1, next 4 for Record 2).
        //            // Let's do that. We define N records, and for each record, we parse its specific zones.

        //            // --- REVISED LOGIC FOR MULTIPLE RECORDS ON A PAGE ---
        //            // Instead of looping through `ocr_line`, we'll loop through our *defined sets of zones*.
        //            // This means `_ocrZones` list should contain the distinct zones for EACH record.
        //            // Example: _ocrZones[0-3] for Record 1, _ocrZones[4-7] for Record 2.

        //            // For simplicity, let's assume `_ocrZones` contains zones for `N` records,
        //            // where each record has 4 fields (Supplier, MilkIn, Customer, MilkOut).
        //            // So, `_ocrZones.Count` should be a multiple of 4.

        //            // If your `_ocrZones` list already contains zones for multiple records (e.g. R1_Supplier, R2_Supplier),
        //            // then we iterate through these predefined records.
        //            // For a beginner, this is the easiest. Define _ocrZones as 4 zones for Row 1, then 4 for Row 2, etc.

        //            // Let's create a record for each set of 4 zones in `_ocrZones`.
        //            // This assumes the order of zones in `_ocrZones` determines the record order.
        //            for (int i = 0; i < _ocrZones.Count; i += 4) // Assuming 4 fields per record
        //            {
        //                MilkRecord record = new MilkRecord();
        //                // Reset defaults (already done by property initializers)
        //                // record.SupplierName = "{cant detect}"; etc
        //                // Create a temporary content dictionary for this record's fields
        //                Dictionary<string, StringBuilder> recordFieldContents = new Dictionary<string, StringBuilder>();
        //                recordFieldContents["SupplierName"] = new StringBuilder();
        //                recordFieldContents["MilkIn"] = new StringBuilder();
        //                recordFieldContents["CustomerName"] = new StringBuilder();
        //                recordFieldContents["MilkOut"] = new StringBuilder();


        //                // Check words against zones for THIS specific record (i.e., _ocrZones[i] to _ocrZones[i+3])
        //                // Get all words from the HOCR document
        //                var allOcrWords = hocrDoc.Descendants(xhtml + "span")
        //                                          .Where(span => (string)span.Attribute("class") == "ocr_word");


        //                for (int j = 0; j < 4 && (i + j) < _ocrZones.Count; j++) // Loop for 4 fields in current record set
        //                {
        //                    OcrZone currentZone = _ocrZones[i + j];

        //                    foreach (var wordSpan in allOcrWords) // Check all words against this specific zone
        //                    {
        //                        string titleAttr = (string)wordSpan.Attribute("title");
        //                        string wordText = wordSpan.Value;

        //                        if (!string.IsNullOrEmpty(titleAttr))
        //                        {
        //                            Regex bboxRegex = new Regex(@"bbox\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)");
        //                            Match bboxMatch = bboxRegex.Match(titleAttr);

        //                            if (bboxMatch.Success)
        //                            {
        //                                int x1 = int.Parse(bboxMatch.Groups[1].Value);
        //                                int y1 = int.Parse(bboxMatch.Groups[2].Value);
        //                                int x2 = int.Parse(bboxMatch.Groups[3].Value);
        //                                int y2 = int.Parse(bboxMatch.Groups[4].Value);
        //                                Rectangle wordRect = new Rectangle(x1, y1, x2 - x1, y2 - y1);
        //                                Rectangle padded = new Rectangle(currentZone.Bounds.X - 5, currentZone.Bounds.Y - 5,
        //                                                                 currentZone.Bounds.Width + 5, currentZone.Bounds.Height + 5);
        //                                if (padded.IntersectsWith(wordRect))
        //                                {
        //                                    // Append word to the correct field name (e.g., "SupplierName")
        //                                    // The FieldName from OcrZone needs to be consistent with MilkRecord properties
        //                                    string baseFieldName = currentZone.FieldName.Split('_')[0]; // e.g., "SupplierName" from "SupplierName_R1"
        //                                    recordFieldContents[baseFieldName].Append(wordText).Append(" ");
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //                // Assign collected text to the MilkRecord fields for this logical record
        //                record.SupplierName = recordFieldContents["SupplierName"].ToString().Trim();
        //                record.MilkIn = recordFieldContents["MilkIn"].ToString().Trim();
        //                record.CustomerName = recordFieldContents["CustomerName"].ToString().Trim();
        //                record.MilkOut = recordFieldContents["MilkOut"].ToString().Trim();

        //                // Add "{cant detect}" if still empty
        //                if (string.IsNullOrEmpty(record.SupplierName)) record.SupplierName = "{cant detect}";
        //                if (string.IsNullOrEmpty(record.MilkIn)) record.MilkIn = "{cant detect}";
        //                if (string.IsNullOrEmpty(record.CustomerName)) record.CustomerName = "{cant detect}";
        //                if (string.IsNullOrEmpty(record.MilkOut)) record.MilkOut = "{cant detect}";

        //                parsedRecords.Add(record);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // In case of XML parsing error or other issues
        //        MilkRecord errorRecord = new MilkRecord();
        //        errorRecord.ParsingInfo = "Error parsing HOCR output: " + ex.Message;
        //        parsedRecords.Clear(); 
        //        parsedRecords.Add(errorRecord); 
        //        MessageBox.Show("Error parsing HOCR output: " + ex.Message, "Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //    // Bind the list of records to the DataGridView
        //    dataGridViewOCR.DataSource = parsedRecords;
        //}

        // Helper method to get the Y1 coordinate from an HOCR bbox string
        private void ParseHocrAndPopulateGrid(string hocr)
        {
            dataGridViewOCR.Rows.Clear();
            textBoxDebugRawOCR.Clear();

            if (_ocrZones == null || _ocrZones.Count == 0)
            {
                MessageBox.Show("No zones loaded. Please define column zones first.");
                return;
            }

            XDocument doc = XDocument.Parse(hocr);

            // 1. Extract all ocr_line blocks (represents a logical row)
            var lines = doc.Descendants()
                .Where(e => e.Attribute("class")?.Value == "ocr_line")
                .ToList();

            // 2. Loop through each line and build a dictionary of field content
            foreach (var line in lines)
            {
                var words = line.Descendants()
                                .Where(w => w.Attribute("class")?.Value == "ocrx_word")
                                .ToList();

                Dictionary<string, string> record = new Dictionary<string, string>();

                foreach (var word in words)
                {
                    string titleAttr = (string)word.Attribute("title");
                    string wordText = CleanOcrText(word.Value);

                    if (string.IsNullOrWhiteSpace(wordText) || wordText.Length < 1)
                        continue;

                    // Confidence filter
                    var confMatch = Regex.Match(titleAttr, @"x_wconf\s+(\d+)");
                    if (confMatch.Success && int.Parse(confMatch.Groups[1].Value) < 45)
                        continue;

                    // Parse word bbox
                    var bboxMatch = Regex.Match(titleAttr, @"bbox (\d+) (\d+) (\d+) (\d+)");
                    if (!bboxMatch.Success) continue;

                    Rectangle wordRect = new Rectangle(
                        int.Parse(bboxMatch.Groups[1].Value),
                        int.Parse(bboxMatch.Groups[2].Value),
                        int.Parse(bboxMatch.Groups[3].Value) - int.Parse(bboxMatch.Groups[1].Value),
                        int.Parse(bboxMatch.Groups[4].Value) - int.Parse(bboxMatch.Groups[2].Value)
                    );

                    // Match this word to a column zone
                    foreach (var zone in _ocrZones)
                    {
                        Rectangle padded = new Rectangle(zone.Bounds.X - 5, zone.Bounds.Y - 1000, zone.Bounds.Width + 10, 2000); // Tall column zone
                        if (padded.IntersectsWith(wordRect))
                        {
                            if (!record.ContainsKey(zone.FieldName))
                                record[zone.FieldName] = "";

                            record[zone.FieldName] += wordText + " ";
                            break;
                        }
                    }

                    // For debugging
                    textBoxDebugRawOCR.AppendText(wordText + " ");
                }

                // 3. If we got something, add to grid
                if (record.Count > 0)
                {
                    var fields = _ocrZones.Select(z => z.FieldName).Distinct().ToList();
                    string[] rowData = fields.Select(f => record.ContainsKey(f) ? record[f].Trim() : "").ToArray();
                    dataGridViewOCR.Rows.Add(rowData);
                }
            }

            // Optional: raw multiline display
            textBoxRawOutput.Text = string.Join(Environment.NewLine, dataGridViewOCR.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Select(r => string.Join(" | ", r.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString()))));
        }



        private int GetBboxY1(XElement element)
        {
            string titleAttr = (string)element.Attribute("title");
            if (string.IsNullOrEmpty(titleAttr)) return 0;

            Regex bboxRegex = new Regex(@"bbox\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)");
            Match bboxMatch = bboxRegex.Match(titleAttr);
            if (bboxMatch.Success)
            {
                return int.Parse(bboxMatch.Groups[2].Value);
            }
            return 0;
        }

        private string GetTextOnlyFromImage(string imagePath)
        {
            try
            {
                // Use a temporary file to store plain text output
                string tempOutputBase = Path.Combine(Path.GetTempPath(), "ocr_text_only");
                string tempOutputTxt = tempOutputBase + ".txt";

                // Create a Tesseract process
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files\Tesseract-OCR\tesseract.exe",
                    Arguments = $"\"{imagePath}\" \"{tempOutputBase}\" -l eng+urd --psm 6 --oem 1",
                    UseShellExecute = false,
                    RedirectStandardOutput = false,
                    RedirectStandardError = true,
                    CreateNoWindow = true

                };



                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                    string stderr = process.StandardError.ReadToEnd();
                    if (!string.IsNullOrEmpty(stderr))
                    {
                        MessageBox.Show("Tesseract error:\n" + stderr);
                    }
                }



                // Read the extracted text
                if (File.Exists(tempOutputTxt))
                {
                    string extractedText = File.ReadAllText(tempOutputTxt, Encoding.UTF8);
                    File.Delete(tempOutputTxt); // Clean up
                    return extractedText;
                }
                else
                {

                    return "Text output not found.";
                }
            }
            catch (Exception ex)
            {
                return $"Error extracting text: {ex.Message}";
            }
        }

        private void LoadZonesFromJson()
        {
            if (File.Exists("zones.json"))
            {
                string json = File.ReadAllText("zones.json");
                _ocrZones = JsonConvert.DeserializeObject<List<OcrZone>>(json);
            }
            else
            {
                _ocrZones = new List<OcrZone>(); 
            }
        }

        private void btnEditZones_Click(object sender, EventArgs e)
        {
            using (FormTemplateDesigner designer = new FormTemplateDesigner(_currentImagePath))
            {
                var result = designer.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadZonesFromJson();
                    LoadLastImage(); 
                }
            }
        }
        private void LoadLastImage()
        {
            string pathFile = "last_image_path.txt";
            if (File.Exists(pathFile))
            {
                string imagePath = File.ReadAllText(pathFile);
                if (File.Exists(imagePath))
                {
                    _currentImagePath = imagePath;
                    pictureBoxImage.Image = Image.FromFile(_currentImagePath);
                }
            }
        }
        private string GetImageId(string imagePath)
        {
            return Path.GetFileName(imagePath).ToLowerInvariant(); 
        }
        public string CleanOcrText(string text)
        {
            // Remove Unicode control characters (e.g., RTL, LTR, etc.)
            return new string(text.Where(c => !char.IsControl(c)).ToArray())
            .Replace("\u200E", "")
            .Replace("\u200F", "")
            .Replace("\u202A", "")
            .Replace("\u202B", "")
            .Replace("\u202C", "")
            .Replace("—", "")
            .Replace("|", "")
            .Replace(")", "")
            .Replace("(", "")
            .Replace("}", "")
            .Replace("{", "")
            .Replace("[", "")
            .Replace("]", "")
            .Replace("‘", "")
            .Replace("’", "")
            .Replace("“", "")
            .Replace("”", "")
            .Replace(".", "")
            .Trim();
        }
        public string PreprocessImage(string inputPath)
        {
            Bitmap original = new Bitmap(inputPath);
            int scale = 2;
            Bitmap scaled = new Bitmap(original, new Size(original.Width * scale, original.Height * scale));
            Bitmap binarized = new Bitmap(scaled.Width, scaled.Height);

            for (int y = 0; y < scaled.Height; y++)
            {
                for (int x = 0; x < scaled.Width; x++)
                {
                    Color pixel = scaled.GetPixel(x, y);
                    int gray = (pixel.R + pixel.G + pixel.B) / 3;
                    Color bw = gray > 128 ? Color.White : Color.Black;
                    binarized.SetPixel(x, y, bw);
                }
            }

            string outputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");
            binarized.Save(outputPath);
            return outputPath;
        }

        private void dataGridViewOCR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    // Class to hold the parsed data for each row
    public class MilkRecord
    {
        public string SupplierName { get; set; } = "{cant detect}";
        public string MilkIn { get; set; } = "{cant detect}";
        public string CustomerName { get; set; } = "{cant detect}";
        public string MilkOut { get; set; } = "{cant detect}";
        public string ParsingInfo { get; set; } = "";
    }

    // Class to define a region (zone) for OCR
    public class OcrZone
    {
        public string FieldName { get; set; }
        public Rectangle Bounds { get; set; }

        public OcrZone(string fieldName, int x, int y, int width, int height)
        {
            FieldName = fieldName;
            Bounds = new Rectangle(x, y, width, height);
        }
    }
}