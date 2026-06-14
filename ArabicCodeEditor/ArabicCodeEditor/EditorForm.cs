using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Antlr4.Runtime;
using Antlr4.Runtime.Tree;


namespace ArabicCodeEditor
{
    public partial class EditorForm : Form
    {
        private TabControl mainTabControl;
        private StatusStrip mainStatusStrip;
        private ToolStripStatusLabel statusLabel;
        private Panel outputPanel;
        private RichTextBox outputTextBox;
        private SplitContainer editorOutputSplit;

        private Dictionary<TabPage, string> tabFilePaths;
        private Dictionary<TabPage, bool> tabIsDirty;

        private Font currentEditorFont;

        private Timer autoSaveTimer;

        private ToolStrip toolStrip;
        private ToolStripMenuItem toolBarToolStripMenuItem;
        private ToolStripMenuItem statusBarToolStripMenuItem;

        // Existing parameterless constructor
        public EditorForm()
        {
            InitializeComponent();
            CommonInitialization(null); // Call common initialization with no initial file
        }

        // NEW: Constructor to receive a file path
        public EditorForm(string initialFilePath)
        {
            InitializeComponent();
            CommonInitialization(initialFilePath); // Call common initialization with the initial file
        }

        // NEW: Common initialization method to avoid code duplication
        private void CommonInitialization(string initialFilePath)
        {
            Text = "محرر النصوص البسيط"; // Changed title to reflect text-only editor
            Width = 1400;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 235, 235);
            Font = new Font("Segoe UI", 9);

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            tabFilePaths = new Dictionary<TabPage, string>();
            tabIsDirty = new Dictionary<TabPage, bool>();
            currentEditorFont = new Font("Consolas", 11);

            MenuStrip mainMenuStrip = CreateMainMenuStrip();
            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);

            toolStrip = CreateMainToolStrip();
            this.Controls.Add(toolStrip);

            mainStatusStrip = CreateStatusStrip();
            this.Controls.Add(mainStatusStrip);

            editorOutputSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = (int)(Height * 0.7),
                BackColor = Color.FromArgb(180, 180, 180)
            };
            this.Controls.Add(editorOutputSplit);
            editorOutputSplit.BringToFront();

            mainTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                RightToLeftLayout = true,
                RightToLeft = RightToLeft.Yes,
                Appearance = TabAppearance.Normal,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            mainTabControl.Selected += MainTabControl_Selected;
            editorOutputSplit.Panel1.Controls.Add(mainTabControl);

            outputPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(5)
            };
            outputTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(255, 255, 220), // Changed to a slightly different light yellow
                ForeColor = Color.FromArgb(0, 128, 0),
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                RightToLeft = RightToLeft.No
            };
            outputPanel.Controls.Add(outputTextBox);
            editorOutputSplit.Panel2.Controls.Add(outputPanel);

            // NEW: Handle initial file loading
            if (!string.IsNullOrEmpty(initialFilePath) && File.Exists(initialFilePath))
            {
                try
                {
                    string fileContent = File.ReadAllText(initialFilePath);
                    AddNewTab(initialFilePath, fileContent);
                    // Mark as not dirty since it's a freshly opened file
                    if (mainTabControl.SelectedTab != null)
                    {
                        tabIsDirty[mainTabControl.SelectedTab] = false;
                        UpdateTabTitle(mainTabControl.SelectedTab);
                        UpdateStatus($"تم فتح الملف: {Path.GetFileName(initialFilePath)}");
                    }
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"خطأ في قراءة الملف الأولي: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    UpdateStatus("فشل فتح الملف الأولي");
                    AddNewTab(); // Open an empty tab if the initial file fails to load
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ غير متوقع أثناء فتح الملف الأولي: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    UpdateStatus("فشل فتح الملف الأولي");
                    AddNewTab(); // Open an empty tab if the initial file fails to load
                }
            }
            else
            {
                AddNewTab(); // If no initial file or file doesn't exist, add a new empty tab
            }

            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 300000;
            autoSaveTimer.Tick += AutoSaveTimer_Tick;
            autoSaveTimer.Start();
        }


        private void InitializeComponent()
        {
            this.SuspendLayout();
            //
            // EditorForm
            //
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Name = "EditorForm";
            this.Text = "EditorForm";
            this.ResumeLayout(false);
        }

        private MenuStrip CreateMainMenuStrip()
        {
            var menuStrip = new MenuStrip();
            menuStrip.RightToLeft = RightToLeft.Yes;
            menuStrip.BackColor = Color.FromArgb(220, 220, 220);

            var fileMenuItem = new ToolStripMenuItem("ملف");
            fileMenuItem.RightToLeft = RightToLeft.Yes;

            var newFileMenuItem = new ToolStripMenuItem("ملف جديد", GetImage("📄", "أيقونة ملف جديد"), (s, e) => AddNewTab());
            newFileMenuItem.RightToLeft = RightToLeft.Yes;
            var openFileMenuItem = new ToolStripMenuItem("فتح ملف", GetImage("📂", "أيقونة فتح ملف"), (s, e) => OpenFile());
            openFileMenuItem.RightToLeft = RightToLeft.Yes;
            var saveFileMenuItem = new ToolStripMenuItem("حفظ", GetImage("💾", "أيقونة حفظ"), (s, e) => SaveFile());
            saveFileMenuItem.RightToLeft = RightToLeft.Yes;
            var saveAsFileMenuItem = new ToolStripMenuItem("حفظ باسم...", GetImage("💾🗂️", "أيقونة حفظ باسم"), (s, e) => SaveFileAs());
            saveAsFileMenuItem.RightToLeft = RightToLeft.Yes;
            var closeTabMenuItem = new ToolStripMenuItem("إغلاق التبويب الحالي", GetImage("✖️", "أيقونة إغلاق تبويب"), (s, e) => CloseCurrentTab());
            closeTabMenuItem.RightToLeft = RightToLeft.Yes;
            var closeAllTabsMenuItem = new ToolStripMenuItem("إغلاق جميع التبويبات", GetImage("❌", "أيقونة إغلاق الكل"), (s, e) => CloseAllTabs());
            closeAllTabsMenuItem.RightToLeft = RightToLeft.Yes;
            var exitMenuItem = new ToolStripMenuItem("خروج", GetImage("🚪", "أيقونة خروج"), (s, e) => Application.Exit());
            exitMenuItem.RightToLeft = RightToLeft.Yes;

            fileMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                newFileMenuItem,
                openFileMenuItem,
                new ToolStripSeparator(),
                saveFileMenuItem,
                saveAsFileMenuItem,
                new ToolStripSeparator(),
                closeTabMenuItem,
                closeAllTabsMenuItem,
                new ToolStripSeparator(),
                exitMenuItem
            });

            var editMenuItem = new ToolStripMenuItem("تحرير");
            editMenuItem.RightToLeft = RightToLeft.Yes;

            var undoMenuItem = new ToolStripMenuItem("تراجع", GetImage("↩️", "أيقونة تراجع"), (s, e) => GetCurrentEditor()?.Undo());
            undoMenuItem.RightToLeft = RightToLeft.Yes;
            var redoMenuItem = new ToolStripMenuItem("إعادة", GetImage("↪️", "أيقونة إعادة"), (s, e) => GetCurrentEditor()?.Redo());
            redoMenuItem.RightToLeft = RightToLeft.Yes;
            var cutMenuItem = new ToolStripMenuItem("قص", GetImage("✂️", "أيقونة قص"), (s, e) => GetCurrentEditor()?.Cut());
            cutMenuItem.RightToLeft = RightToLeft.Yes;
            var copyMenuItem = new ToolStripMenuItem("نسخ", GetImage("📄", "أيقونة نسخ"), (s, e) => GetCurrentEditor()?.Copy());
            copyMenuItem.RightToLeft = RightToLeft.Yes;
            var pasteMenuItem = new ToolStripMenuItem("لصق", GetImage("📋", "أيقونة لصق"), (s, e) => GetCurrentEditor()?.Paste());
            pasteMenuItem.RightToLeft = RightToLeft.Yes;
            var selectAllMenuItem = new ToolStripMenuItem("تحديد الكل", GetImage("📝", "أيقونة تحديد الكل"), (s, e) => GetCurrentEditor()?.SelectAll());
            selectAllMenuItem.RightToLeft = RightToLeft.Yes;
            var findReplaceMenuItem = new ToolStripMenuItem("بحث واستبدال...", GetImage("🔎", "أيقونة بحث واستبدال"), (s, e) => ShowFindReplaceDialog());

            findReplaceMenuItem.RightToLeft = RightToLeft.Yes;

            editMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                undoMenuItem,
                redoMenuItem,
                new ToolStripSeparator(),
                cutMenuItem,
                copyMenuItem,
                pasteMenuItem,
                selectAllMenuItem,
                new ToolStripSeparator(),
                findReplaceMenuItem
            });

            var viewMenuItem = new ToolStripMenuItem("عرض");
            viewMenuItem.RightToLeft = RightToLeft.Yes;

            var zoomInMenuItem = new ToolStripMenuItem("تكبير الخط", GetImage("➕", "أيقونة تكبير الخط"), (s, e) => AdjustFont(1));
            zoomInMenuItem.RightToLeft = RightToLeft.Yes;
            var zoomOutMenuItem = new ToolStripMenuItem("تصغير الخط", GetImage("➖", "أيقونة تصغير الخط"), (s, e) => AdjustFont(-1));
            zoomOutMenuItem.RightToLeft = RightToLeft.Yes;
            var resetFontMenuItem = new ToolStripMenuItem("إعادة تعيين الخط", GetImage("📏", "أيقونة إعادة تعيين الخط"), (s, e) => ResetFont());
            resetFontMenuItem.RightToLeft = RightToLeft.Yes;
            var toggleWordWrapMenuItem = new ToolStripMenuItem("تبديل التفاف النص", GetImage("🔠", "أيقونة التفاف النص"), (s, e) => ToggleWordWrap());
            toggleWordWrapMenuItem.RightToLeft = RightToLeft.Yes;
            var toggleEditorRTLMenuItem = new ToolStripMenuItem("تبديل اتجاه المحرر", GetImage("↔️", "أيقونة تبديل اتجاه النص"), (s, e) => ToggleEditorRTL());
            toggleEditorRTLMenuItem.RightToLeft = RightToLeft.Yes;

            toolBarToolStripMenuItem = new ToolStripMenuItem("شريط الأدوات", null, (s, e) => ToolBarToolStripMenuItem_Click(s, e));
            toolBarToolStripMenuItem.Checked = true;
            toolBarToolStripMenuItem.RightToLeft = RightToLeft.Yes;

            statusBarToolStripMenuItem = new ToolStripMenuItem("شريط الحالة", null, (s, e) => StatusBarToolStripMenuItem_Click(s, e));
            statusBarToolStripMenuItem.Checked = true;
            statusBarToolStripMenuItem.RightToLeft = RightToLeft.Yes;

            viewMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                zoomInMenuItem,
                zoomOutMenuItem,
                resetFontMenuItem,
                new ToolStripSeparator(),
                toggleWordWrapMenuItem,
                toggleEditorRTLMenuItem,
                new ToolStripSeparator(),
                toolBarToolStripMenuItem,
                statusBarToolStripMenuItem
            });

            var toolsMenuItem = new ToolStripMenuItem("أدوات");
            toolsMenuItem.RightToLeft = RightToLeft.Yes;

            var chooseFontMenuItem = new ToolStripMenuItem("الخط...", GetImage("🅰️", "أيقونة الخط"), (s, e) => ChooseFont());
            chooseFontMenuItem.RightToLeft = RightToLeft.Yes;
            var textColorMenuItem = new ToolStripMenuItem("لون النص...", GetImage("🎨", "أيقونة لون النص"), (s, e) => ChooseTextColor());
            textColorMenuItem.RightToLeft = RightToLeft.Yes;

            toolsMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                chooseFontMenuItem,
                textColorMenuItem
            });

            var helpMenuItem = new ToolStripMenuItem("مساعدة");
            helpMenuItem.RightToLeft = RightToLeft.Yes;
            var aboutMenuItem = new ToolStripMenuItem("حول", GetImage("ℹ️", "أيقونة حول"), (s, e) => ShowAboutDialog());
            aboutMenuItem.RightToLeft = RightToLeft.Yes;

            helpMenuItem.DropDownItems.Add(aboutMenuItem);

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                fileMenuItem,
                editMenuItem,
                viewMenuItem,
                toolsMenuItem,
                helpMenuItem
            });

            return menuStrip;
        }

        private ToolStrip CreateMainToolStrip()
        {
            var toolStrip = new ToolStrip();
            toolStrip.RightToLeft = RightToLeft.Yes;
            toolStrip.BackColor = Color.FromArgb(230, 230, 230);

            toolStrip.Items.Add(new ToolStripButton("جديد", GetImage("📄", "ملف جديد"), (s, e) => AddNewTab()));
            toolStrip.Items.Add(new ToolStripButton("فتح", GetImage("📂", "فتح ملف"), (s, e) => OpenFile()));
            toolStrip.Items.Add(new ToolStripButton("حفظ", GetImage("💾", "حفظ ملف"), (s, e) => SaveFile()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("قص", GetImage("✂️", "قص"), (s, e) => GetCurrentEditor()?.Cut()));
            toolStrip.Items.Add(new ToolStripButton("نسخ", GetImage("📄", "نسخ"), (s, e) => GetCurrentEditor()?.Copy()));
            toolStrip.Items.Add(new ToolStripButton("لصق", GetImage("📋", "لصق"), (s, e) => GetCurrentEditor()?.Paste()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("بحث", GetImage("🔎", "بحث"), (s, e) => ShowFindReplaceDialog()));
            toolStrip.Items.Add(new ToolStripButton("تنفيذ", GetImage("▶️", "تنفيذ"), Trim_Text));
            toolStrip.Items.Add(new ToolStripButton("تحليل ANTLR", GetImage("📝", "تحليل ANTLR"), AnalyzeANTLR_Click));


            return toolStrip;
        }

        private StatusStrip CreateStatusStrip()
        {
            var statusStrip = new StatusStrip();
            statusStrip.RightToLeft = RightToLeft.Yes;
            statusStrip.BackColor = Color.FromArgb(220, 220, 220);

            statusLabel = new ToolStripStatusLabel("جاهز");
            statusLabel.RightToLeft = RightToLeft.Yes;
            statusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            statusLabel.BorderStyle = Border3DStyle.Etched;
            statusStrip.Items.Add(statusLabel);

            return statusStrip;
        }

        private Image GetImage(string iconOrImagePath, string description)
        {
            // Try to load as a file path first (for compatibility if actual image files exist)
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, iconOrImagePath);
            if (File.Exists(imagePath))
            {
                try
                {
                    using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        return Image.FromStream(stream);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading image {iconOrImagePath}: {ex.Message}");
                    // Fall through to emoji drawing if file loading fails
                }
            }

            // If not a file path or file loading failed, treat as an emoji/symbol
            Bitmap bitmap = new Bitmap(16, 16); // Standard icon size
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.FillRectangle(Brushes.Transparent, 0, 0, 16, 16); // Transparent background
                // Use a font that supports emojis, like Segoe UI Emoji or a generic sans-serif
                // Note: Font availability varies by system. Segoe UI Emoji is common on Windows.
                Font emojiFont = new Font("Segoe UI Emoji", 12, FontStyle.Regular); // Slightly larger for visibility
                SizeF textSize = g.MeasureString(iconOrImagePath, emojiFont);

                // Center the emoji
                float x = (bitmap.Width - textSize.Width) / 2;
                float y = (bitmap.Height - textSize.Height) / 2;

                g.DrawString(iconOrImagePath, emojiFont, Brushes.Black, x, y);
            }
            return bitmap;
        }


        private void AddNewTab(string filePath = null, string content = "")
        {
            TabPage newTab = new TabPage();
            RichTextBox editorTextBox = new RichTextBox();
            Panel lineNumberPanel = new Panel();

            newTab.Text = filePath != null ? Path.GetFileName(filePath) : "جديد " + (mainTabControl.TabCount + 1);
            newTab.Padding = new Padding(0);

            lineNumberPanel.Dock = DockStyle.Left;
            lineNumberPanel.Width = 35;
            lineNumberPanel.BackColor = Color.FromArgb(240, 240, 240);
            lineNumberPanel.ForeColor = Color.DarkGray;
            lineNumberPanel.Font = new Font("Consolas", currentEditorFont.Size);
            lineNumberPanel.Paint += (s, e) => DrawLineNumbers(editorTextBox, e.Graphics);

            editorTextBox.Dock = DockStyle.Fill;
            editorTextBox.AcceptsTab = true;
            editorTextBox.WordWrap = false;
            editorTextBox.ScrollBars = RichTextBoxScrollBars.Both;
            editorTextBox.BackColor = Color.White;
            editorTextBox.ForeColor = Color.Black;
            editorTextBox.Font = currentEditorFont;
            editorTextBox.BorderStyle = BorderStyle.None;
            editorTextBox.RightToLeft = RightToLeft.No;
            editorTextBox.Text = content;

            editorTextBox.TextChanged += EditorTextBox_TextChanged;
            editorTextBox.VScroll += (s, e) => lineNumberPanel.Invalidate();
            editorTextBox.Resize += (s, e) => lineNumberPanel.Invalidate();
            editorTextBox.ContentsResized += (s, e) => lineNumberPanel.Invalidate();
            editorTextBox.KeyDown += EditorTextBox_KeyDown;

            newTab.Controls.Add(editorTextBox);
            newTab.Controls.Add(lineNumberPanel);

            mainTabControl.Controls.Add(newTab);
            mainTabControl.SelectedTab = newTab;

            tabFilePaths[newTab] = filePath;
            tabIsDirty[newTab] = false;

            UpdateTabTitle(newTab);
            UpdateStatus("جاهز");
            // Removed: ApplySyntaxHighlighting(editorTextBox); // No syntax highlighting for plain text files
        }

        private void MainTabControl_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPage != null)
            {
                UpdateStatus($"التبويب المحدد: {e.TabPage.Text}");
                // No need to apply syntax highlighting for plain text files
            }
        }

        private void DrawLineNumbers(RichTextBox editor, Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), g.ClipBounds);

            int firstCharIndex = editor.GetCharIndexFromPosition(new Point(1, 1));
            int firstLine = editor.GetLineFromCharIndex(firstCharIndex);

            int lastCharIndex = editor.GetCharIndexFromPosition(new Point(1, editor.Height - 1));
            int lastLine = editor.GetLineFromCharIndex(lastCharIndex);

            if (lastCharIndex + 1 < editor.TextLength)
            {
                lastLine = editor.GetLineFromCharIndex(lastCharIndex + 1);
            }

            for (int i = firstLine; i <= lastLine; i++)
            {
                PointF lineStartPoint = editor.GetPositionFromCharIndex(editor.GetFirstCharIndexFromLine(i));

                string lineNumberText = (i + 1).ToString();
                SizeF textSize = g.MeasureString(lineNumberText, editor.Font);
                g.DrawString(lineNumberText, editor.Font, new SolidBrush(Color.DarkGray),
                                new PointF(g.ClipBounds.Width - textSize.Width - 5, lineStartPoint.Y + 2));
            }
        }

        private void EditorTextBox_TextChanged(object sender, EventArgs e)
        {
            RichTextBox currentEditor = sender as RichTextBox;
            if (currentEditor == null || mainTabControl.SelectedTab == null) return;

            // Removed: ApplySyntaxHighlighting(currentEditor); // No syntax highlighting for plain text files

            if (!tabIsDirty[mainTabControl.SelectedTab])
            {
                tabIsDirty[mainTabControl.SelectedTab] = true;
                UpdateTabTitle(mainTabControl.SelectedTab);
                UpdateStatus("معدل");
            }

            Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
            if (lineNumberPanel != null)
            {
                lineNumberPanel.Invalidate();
            }
        }

        // Removed: ApplySyntaxHighlighting method entirely as it's no longer needed.

        private void UpdateTabTitle(TabPage tab)
        {
            string originalText = tabFilePaths.ContainsKey(tab) && tabFilePaths[tab] != null ? Path.GetFileName(tabFilePaths[tab]) : "جديد " + (mainTabControl.Controls.IndexOf(tab) + 1);
            if (tabIsDirty.ContainsKey(tab) && tabIsDirty[tab])
            {
                tab.Text = originalText + " *";
            }
            else
            {
                tab.Text = originalText;
            }
        }

        private void UpdateStatus(string message)
        {
            if (statusLabel != null)
            {
                statusLabel.Text = message;
            }
        }

        private RichTextBox GetCurrentEditor()
        {
            if (mainTabControl.SelectedTab != null)
            {
                return mainTabControl.SelectedTab.Controls.OfType<RichTextBox>().FirstOrDefault();
            }
            return null;
        }

        private void OpenFile()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Filter to only text files
                openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.Title = "فتح ملف نصي";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = openFileDialog.FileName;
                        string fileContent = File.ReadAllText(filePath);

                        // Check if the file is already open
                        TabPage existingTab = tabFilePaths.FirstOrDefault(x => x.Value == filePath).Key;
                        if (existingTab != null)
                        {
                            mainTabControl.SelectedTab = existingTab;
                            RichTextBox existingEditor = GetCurrentEditor();
                            if (existingEditor != null)
                            {
                                existingEditor.Text = fileContent; // Reload content in case it changed externally
                                tabIsDirty[existingTab] = false;
                                UpdateTabTitle(existingTab);
                                UpdateStatus($"تم تحديث الملف: {Path.GetFileName(filePath)}");
                            }
                        }
                        else
                        {
                            AddNewTab(filePath, fileContent);
                            tabIsDirty[mainTabControl.SelectedTab] = false; // Newly opened file is not dirty
                            UpdateTabTitle(mainTabControl.SelectedTab);
                            UpdateStatus($"تم فتح الملف: {Path.GetFileName(filePath)}");
                        }
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"خطأ في قراءة الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                        UpdateStatus("فشل فتح الملف");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                        UpdateStatus("فشل فتح الملف");
                    }
                }
            }
        }

        private void SaveFile()
        {
            TabPage currentTab = mainTabControl.SelectedTab;
            if (currentTab == null)
            {
                MessageBox.Show("لا يوجد تبويب مفتوح للحفظ.", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            string filePath = tabFilePaths.ContainsKey(currentTab) ? tabFilePaths[currentTab] : null;

            if (filePath == null)
            {
                SaveFileAs(); // إذا لم يتم حفظ الملف من قبل، اطلب حفظ باسم
            }
            else
            {
                try
                {
                    RichTextBox editor = GetCurrentEditor();
                    if (editor != null)
                    {
                        File.WriteAllText(filePath, editor.Text);
                        tabIsDirty[currentTab] = false;
                        UpdateTabTitle(currentTab);
                        UpdateStatus($"تم حفظ الملف: {Path.GetFileName(filePath)}");
                    }
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"خطأ في حفظ الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    UpdateStatus("فشل حفظ الملف");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ غير متوقع أثناء الحفظ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                    UpdateStatus("فشل حفظ الملف");
                }
            }
        }

        private void SaveFileAs()
        {
            TabPage currentTab = mainTabControl.SelectedTab;
            if (currentTab == null)
            {
                MessageBox.Show("لا يوجد تبويب مفتوح للحفظ.", "حفظ باسم", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // Filter to only text files
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "حفظ ملف نصي باسم...";
                saveFileDialog.FileName = Path.GetFileName(tabFilePaths.ContainsKey(currentTab) && tabFilePaths[currentTab] != null ? tabFilePaths[currentTab] : "جديد.txt");

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;
                        RichTextBox editor = GetCurrentEditor();
                        if (editor != null)
                        {
                            File.WriteAllText(filePath, editor.Text);
                            tabFilePaths[currentTab] = filePath;
                            tabIsDirty[currentTab] = false;
                            UpdateTabTitle(currentTab);
                            UpdateStatus($"تم حفظ الملف باسم: {Path.GetFileName(filePath)}");
                        }
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"خطأ في حفظ الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                        UpdateStatus("فشل حفظ الملف");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"حدث خطأ غير متوقع أثناء الحفظ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                        UpdateStatus("فشل حفظ الملف");
                    }
                }
            }
        }

        private void CloseCurrentTab()
        {
            if (mainTabControl.SelectedTab != null)
            {
                TabPage currentTab = mainTabControl.SelectedTab;
                if (tabIsDirty.ContainsKey(currentTab) && tabIsDirty[currentTab])
                {
                    DialogResult result = MessageBox.Show(
                        $"هل تريد حفظ التغييرات على {currentTab.Text} قبل الإغلاق؟",
                        "حفظ التغييرات",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

                    if (result == DialogResult.Yes)
                    {
                        SaveFile();
                        if (tabIsDirty[currentTab]) // If save failed, don't close
                            return;
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        return;
                    }
                }
                tabFilePaths.Remove(currentTab);
                tabIsDirty.Remove(currentTab);
                mainTabControl.Controls.Remove(currentTab);
                UpdateStatus("تم إغلاق التبويب.");
                if (mainTabControl.TabCount == 0)
                {
                    AddNewTab(); // Add a new empty tab if all are closed
                }
            }
        }

        private void CloseAllTabs()
        {
            // Iterate in reverse to avoid issues with collection modification
            for (int i = mainTabControl.TabCount - 1; i >= 0; i--)
            {
                mainTabControl.SelectedTab = mainTabControl.TabPages[i]; // Select the tab to make CloseCurrentTab work
                CloseCurrentTab();
            }
        }

        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {

        }

        private void AdjustFont(int sizeChange)
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                float newSize = editor.Font.Size + sizeChange;
                if (newSize > 5 && newSize < 72) // Reasonable font size limits
                {
                    currentEditorFont = new Font(editor.Font.FontFamily, newSize);
                    editor.Font = currentEditorFont;
                    // Update line number panel font as well
                    Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
                    if (lineNumberPanel != null)
                    {
                        lineNumberPanel.Font = new Font("Consolas", currentEditorFont.Size);
                        lineNumberPanel.Invalidate();
                    }
                }
            }
        }

        // NEW: Add the missing ResetFont method, correcting the CS0114 warning
        public new void ResetFont() // Using 'new' keyword to explicitly hide the base method
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                currentEditorFont = new Font("Consolas", 11); // Reset to default font
                editor.Font = currentEditorFont;
                Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
                if (lineNumberPanel != null)
                {
                    lineNumberPanel.Font = new Font("Consolas", currentEditorFont.Size);
                    lineNumberPanel.Invalidate();
                }
                UpdateStatus("تم إعادة تعيين الخط.");
            }
        }


        // NEW: Add the missing ToggleWordWrap method
        private void ToggleWordWrap()
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                editor.WordWrap = !editor.WordWrap;
                UpdateStatus($"تبديل التفاف النص: {(editor.WordWrap ? "تشغيل" : "إيقاف")}");
                // Invalidate line number panel if word wrap changes to re-calculate lines
                Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
                if (lineNumberPanel != null)
                {
                    lineNumberPanel.Invalidate();
                }
            }
        }

        // NEW: Add the missing ToggleEditorRTL method
        private void ToggleEditorRTL()
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                editor.RightToLeft = (editor.RightToLeft == RightToLeft.Yes) ? RightToLeft.No : RightToLeft.Yes;
                UpdateStatus($"تبديل اتجاه المحرر: {(editor.RightToLeft == RightToLeft.Yes ? "يمين لليسار" : "يسار لليمين")}");
                // Invalidate line number panel as text layout changes
                Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
                if (lineNumberPanel != null)
                {
                    lineNumberPanel.Invalidate();
                }
            }
        }


        // NEW: ShowFindReplaceDialog placeholder method
        private void ShowFindReplaceDialog()
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                // In a real application, you would open a new FindReplaceForm here
                MessageBox.Show("سيتم فتح نافذة البحث والاستبدال هنا.", "بحث واستبدال", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                UpdateStatus("نافذة البحث والاستبدال جاهزة.");
            }
            else
            {
                UpdateStatus("لا يوجد محرر نشط للبحث والاستبدال.");
            }
        }

        // NEW: ChooseFont placeholder method
        private void ChooseFont()
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                using (FontDialog fontDialog = new FontDialog())
                {
                    fontDialog.Font = editor.Font;
                    if (fontDialog.ShowDialog() == DialogResult.OK)
                    {
                        currentEditorFont = fontDialog.Font;
                        editor.Font = currentEditorFont;
                        Panel lineNumberPanel = mainTabControl.SelectedTab.Controls.OfType<Panel>().FirstOrDefault();
                        if (lineNumberPanel != null)
                        {
                            lineNumberPanel.Font = new Font("Consolas", currentEditorFont.Size);
                            lineNumberPanel.Invalidate();
                        }
                        UpdateStatus("تم تغيير الخط.");
                    }
                }
            }
        }

        // NEW: ChooseTextColor placeholder method
        private void ChooseTextColor()
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor != null)
            {
                using (ColorDialog colorDialog = new ColorDialog())
                {
                    colorDialog.Color = editor.ForeColor;
                    if (colorDialog.ShowDialog() == DialogResult.OK)
                    {
                        editor.ForeColor = colorDialog.Color;
                        UpdateStatus("تم تغيير لون النص.");
                    }
                }
            }
        }

        // NEW: ShowAboutDialog placeholder method
        private void ShowAboutDialog()
        {
            MessageBox.Show("محرر نصوص بسيط\nالإصدار 1.0\nالمطورون:\n• م/محمد عبده ثابت\n• م/محمد نشوان الفقيه", "حول محرر النصوص البسيط", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            UpdateStatus("معلومات حول التطبيق.");
        }

        // NEW: ToolBarToolStripMenuItem_Click method
        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStrip.Visible = !toolStrip.Visible;
            toolBarToolStripMenuItem.Checked = toolStrip.Visible;
            UpdateStatus($"شريط الأدوات: {(toolStrip.Visible ? "مرئي" : "مخفي")}");
        }

        // NEW: StatusBarToolStripMenuItem_Click method
        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mainStatusStrip.Visible = !mainStatusStrip.Visible;
            statusBarToolStripMenuItem.Checked = mainStatusStrip.Visible;
            UpdateStatus($"شريط الحالة: {(mainStatusStrip.Visible ? "مرئي" : "مخفي")}");
        }

        // NEW: EditorTextBox_KeyDown event handler
        private void EditorTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // This is a placeholder. You might add custom key handling here later.
            // For example, to handle specific shortcuts or input behaviors.
            // This method was referenced in AddNewTab but not provided.
        }
        // EditorForm.cs (inside your EditorForm class)

        private void Trim_Text(object sender, EventArgs e)
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor == null)
            {
                UpdateStatus("لا يوجد محرر نشط لتقسيم النص.");
                MessageBox.Show("لا يوجد تبويب مفتوح لتقسيم النص.", "تقسيم النص", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            string fullText = editor.Text;

            if (string.IsNullOrWhiteSpace(fullText))
            {
                UpdateStatus("المحرر فارغ، لا يوجد نص لتقسيمه.");
                MessageBox.Show("المحرر فارغ. يرجى إدخال نص لتقسيمه.", "تقسيم النص", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            // Pass the full text content to the WordMatrixForm
            WordMatrixForm matrixForm = new WordMatrixForm(fullText);
            matrixForm.ShowDialog(); // Show it as a dialog so execution pauses until it's closed

            UpdateStatus("تم فتح نافذة مصفوفة الكلمات للمعالجة والعرض.");
        }


        private void AnalyzeANTLR_Click(object sender, EventArgs e)
        {
            RichTextBox editor = GetCurrentEditor();
            if (editor == null || string.IsNullOrWhiteSpace(editor.Text))
            {
                MessageBox.Show("لا يوجد نص لتحليله.", "تحليل ANTLR", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            try
            {
                // 1. الإعداد القياسي
                var inputStream = new AntlrInputStream(editor.Text);
                var lexer = new ArabicGrammarLexer(inputStream);
                var tokens = new CommonTokenStream(lexer);
                var parser = new ArabicGrammarParser(tokens);

                // --- هذا هو الجزء الجديد والمهم ---

                // 2. إنشاء مستمع الأخطاء المخصص
                var errorListener = new CustomErrorListener();

                // 3. إزالة المستمع الافتراضي (الذي يطبع للـ Console)
                parser.RemoveErrorListeners();

                // 4. إضافة المستمع المخصص (الذي يخزن الأخطاء)
                parser.AddErrorListener(errorListener);

                // 5. بدء التحليل
                var context = parser.program();

                // 6. التحقق إذا كان المستمع قد التقط أي أخطاء
                if (errorListener.HasErrors)
                {
                    Clipboard.SetText(errorListener.ErrorMessages.ToString());

                    // إذا وجدت أخطاء، اعرضها في MessageBox
                    MessageBox.Show(errorListener.ErrorMessages.ToString(), "أخطاء تحليل (Syntax Errors)", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                }
                else
                {
                    // إذا كان الكود سليماً 100%، اعرض شجرة التحليل
                    MessageBox.Show(context.ToStringTree(parser), "شجرة التحليل (نجح)", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                }
            }
            catch (Exception ex)
            {
                // هذا سيلتقط فقط الأخطاء الفادحة (مثل خطأ في الكود نفسه)
                MessageBox.Show($"حدث خطأ فادح أثناء التحليل: {ex.Message}", "خطأ ANTLR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        // --- يمكنك إضافة هذه الفئة في أسفل ملف الكود الخاص بالفورم ---
        /// <summary>
        /// فئة مخصصة لالتقاط أخطاء ANTLR بدلاً من طباعتها في الكونسول.
        /// </summary>
        public class CustomErrorListener : BaseErrorListener
        {
            // متغير لتخزين رسائل الخطأ
            public StringBuilder ErrorMessages { get; } = new StringBuilder();

            // متغير لمعرفة ما إذا كان قد حدث خطأ أم لا
            public bool HasErrors { get; private set; } = false;

            // --- يجب أن تكون هذه الدالة داخل فئة CustomErrorListener ---

            public override void SyntaxError(TextWriter output, IRecognizer recognizer, IToken offendingSymbol, int line, int charPositionInLine, string msg, RecognitionException e)
            {
                HasErrors = true;
                // تنسيق رسالة الخطأ
                ErrorMessages.AppendLine($"خطأ في السطر {line} عند الحرف {charPositionInLine}: {msg}");

                // ملاحظة: نحن نتجاهل المعامل 'output' لأننا نجمع الأخطاء 
                // في 'ErrorMessages' بدلاً من إرسالها إلى 'TextWriter'
            }
        }

    }
}