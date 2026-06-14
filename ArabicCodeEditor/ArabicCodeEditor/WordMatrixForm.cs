// WordMatrixForm.cs
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization; // For Character.IsPunctuation, IsSymbol, IsDigit, IsLetter



namespace ArabicCodeEditor // Or ArabicTextEditor, ensure this matches your project's namespace
{
    public partial class WordMatrixForm : Form
    {
        private DataGridView dgvWords;
        private Button btnSaveWords;

        public WordMatrixForm(string fullTextContent)
        {
            InitializeComponent();
            InitializeCustomComponents(fullTextContent);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "WordMatrixForm";
            this.Text = "مصفوفة الكلمات الدقيقة";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ResumeLayout(false);
        }

        private void InitializeCustomComponents(string fullTextContent)
        {
            Text = "مصفوفة الكلمات الدقيقة";
            Width = 950;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);
            Font = new Font("Segoe UI", 10);

           

            dgvWords = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells,
                ScrollBars = ScrollBars.Both,

                BackgroundColor = Color.White,
                RightToLeft = RightToLeft.Yes,

                BorderStyle = BorderStyle.FixedSingle, // تغيير إلى FixedSingle لإطار أكثر وضوحًا للجدول
                CellBorderStyle = DataGridViewCellBorderStyle.Single, // <--- خطوط واضحة بين جميع الخلايا (أفقي ورأسي)
                GridColor = Color.LightGray, // لون خطوط الشبكة (يمكنك جعله أغمق قليلاً مثل Color.Silver)

                DefaultCellStyle =
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    WrapMode = DataGridViewTriState.False,
                    Padding = new Padding(5)
                },

                // --- تغييرات خصائص رأس الأعمدة لضمان العرض الكامل ---
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize, // <--- هذا يضمن تعديل ارتفاع رأس العمود
                ColumnHeadersDefaultCellStyle =
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = Color.FromArgb(220, 230, 240),
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.FromArgb(220, 230, 240),
                    WrapMode = DataGridViewTriState.False, // التأكد من عدم التفاف النص في رأس العمود
                    Padding = new Padding(5)
                },
                EnableHeadersVisualStyles = false,
                // --- نهاية تغييرات رأس الأعمدة ---

                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(dgvWords);

            btnSaveWords = new Button
            {
                Text = "حفظ الرموز المقسمة في ملف",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(90, 155, 213),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0, MouseDownBackColor = Color.FromArgb(70, 135, 193), MouseOverBackColor = Color.FromArgb(110, 175, 233) },
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnSaveWords.Click += BtnSaveWords_Click;
            this.Controls.Add(btnSaveWords);

            string[][] wordsMatrix = ProcessTextToMatrix(fullTextContent);
            DisplayWordsInDataGridView(wordsMatrix);

            foreach (DataGridViewColumn column in dgvWords.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            

        }

        private string[][] ProcessTextToMatrix(string fullText)
        {
            if (string.IsNullOrWhiteSpace(fullText))
                return new string[0][];

            // كلمات محجوزة (عربي وإنجليزي مبدئية)
            HashSet<string> keywords = new HashSet<string>
            {
                "int", "real", "bool", "if", "else", "print", "input", "while", "return",
                "إذا", "وإلا", "اطبع", "عدد", "نص", "منطق", "طالما", "افعل", "ارجع", "أدخل"
            };

            HashSet<string> arithmeticOperators = new HashSet<string> { "+", "-", "*", "/", "%" };
            HashSet<string> logicalOperators = new HashSet<string> { ">", "<", ">=", "<=", "==", "!=", "===", "!==", "ليس", "أكبر", "أصغر" };
            HashSet<string> logicalConnectors = new HashSet<string> { "و", "أو", "&&", "||" };
            HashSet<string> assignmentOperators = new HashSet<string> { "=" };
            HashSet<string> punctuationMarks = new HashSet<string> { "(", ")", "[", "]", "{", "}", ",", ";", "،", "." };

            Dictionary<string, string> uniqueTokens = new Dictionary<string, string>();

            string[] lines = fullText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            List<string[]> result = new List<string[]>();

            string pattern = @"([\p{L}\p{Mn}\p{Mc}]+)|(\d+(\.\d+)?)|([^\s])";

            foreach (string line in lines)
            {
                string codeLine = line;

                // --- تجاهل التعليقات ---
                int commentIndex = line.IndexOf("//");
                if (commentIndex == -1)
                    commentIndex = line.IndexOf("#");

                if (commentIndex >= 0)
                    codeLine = line.Substring(0, commentIndex);

                if (string.IsNullOrWhiteSpace(codeLine))
                    continue;

                MatchCollection matches = Regex.Matches(codeLine, pattern);

                foreach (Match match in matches)
                {
                    string token = match.Value;

                    if (string.IsNullOrWhiteSpace(token))
                        continue;

                    string type;

                    if (keywords.Contains(token))
                        type = "كلمة محجوزة";
                    else if (arithmeticOperators.Contains(token))
                        type = "عملية حسابية";
                    else if (logicalOperators.Contains(token))
                        type = "عملية منطقية";
                    else if (logicalConnectors.Contains(token))
                        type = "عامل ربط منطقي";
                    else if (assignmentOperators.Contains(token))
                        type = "عملية إسناد";
                    else if (punctuationMarks.Contains(token))
                        type = "علامة";
                    else if (Regex.IsMatch(token, @"^\d+(\.\d+)?$"))
                        type = "عدد";
                    else if (Regex.IsMatch(token, @"^[\p{L}_][\p{L}\p{N}_]*$"))
                        type = "معرف";
                    else
                        type = "غير معروف";

                    if (!uniqueTokens.ContainsKey(token))
                    {
                        uniqueTokens[token] = type;
                        result.Add(new string[] { token, type });
                    }
                }
            }

            return result.ToArray();
        }



        private void DisplayWordsInDataGridView(string[][] wordsMatrix)
        {
            if (wordsMatrix == null || wordsMatrix.Length == 0 || wordsMatrix.All(line => line.Length == 0))
            {
                MessageBox.Show("لا توجد كلمات أو رموز دقيقة لعرضها.", "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            int maxColumns = 0;
            foreach (var line in wordsMatrix)
            {
                if (line != null && line.Length > maxColumns)
                {
                    maxColumns = line.Length;
                }
            }

            dgvWords.Columns.Clear();
            dgvWords.Rows.Clear();

            for (int i = 0; i < Math.Max(1, maxColumns); i++)
            {
                dgvWords.Columns.Add($"Col{i}", $"الرمز {i + 1}");
            }

            foreach (var lineTokens in wordsMatrix)
            {
                var rowData = new string[dgvWords.ColumnCount];
                for (int i = 0; i < lineTokens.Length; i++)
                {
                    if (i < rowData.Length)
                    {
                        rowData[i] = lineTokens[i];
                    }
                }
                dgvWords.Rows.Add(rowData);
            }
        }

        private void BtnSaveWords_Click(object sender, System.EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "حفظ الكلمات المقسمة بدقة";
                saveFileDialog.FileName = "PreciseTokens.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        const string rowSeparatorPrefix = "--- LINE_END_MARKER_";
                        string rowSeparator = $"{rowSeparatorPrefix}{Guid.NewGuid().ToString("N").ToUpperInvariant()} ---";

                        for (int i = 0; i < dgvWords.Rows.Count; i++)
                        {
                            DataGridViewRow row = dgvWords.Rows[i];

                            if (!row.IsNewRow)
                            {
                                var tokensInRow = row.Cells.OfType<DataGridViewCell>()
                                                          .Where(cell => cell.Value != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                                                          .Select(cell => cell.Value.ToString())
                                                          .ToList();

                                foreach (var token in tokensInRow)
                                {
                                    sb.AppendLine(token);
                                }

                                if (i < dgvWords.Rows.Count - 1 || tokensInRow.Count > 0)
                                {
                                    sb.AppendLine(rowSeparator);
                                }
                            }
                        }

                        File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show($"تم حفظ الرموز الدقيقة بنجاح في: {Path.GetFileName(saveFileDialog.FileName)}", "حفظ دقيق", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"خطأ في حفظ الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    }
                }
            }
        }
    }
}