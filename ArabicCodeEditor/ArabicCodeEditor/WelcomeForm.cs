// Form1: WelcomeForm.cs
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ArabicCodeEditor
{
    public class WelcomeForm : Form
    {
        private string projectsPath;
        private ListBox recentList;
        private Label recentProjectsHintLabel;

        public WelcomeForm()
        {
            // إعدادات النافذة الرئيسية
            Text = "Codesam - الصفحة الرئيسية";
            Width = 1200;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            projectsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            var middlePanel = CreateMiddlePanel();
            var leftPanel = CreateLeftPanel();
            var rightPanel = CreateRightPanel();

            Controls.Add(middlePanel);
            Controls.Add(leftPanel);
            Controls.Add(rightPanel);

            LoadRecentProjects();
        }

        private Panel CreateLeftPanel()
        {
            var panel = new Panel
            {
                Width = 280,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(240, 240, 245),
                Padding = new Padding(20)
            };

            var labelTitle = new Label
            {
                Text = "بدء العمل",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleLeft, // محاذاة لليمين
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                ForeColor = Color.FromArgb(40, 40, 40)
            };

            var actionsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                RowCount = 3,
                ColumnCount = 1,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 10)
            };
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            actionsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            actionsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            actionsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var btnNewProject = CreateActionLink("مشروع جديد...", Color.FromArgb(0, 122, 204), () =>
            {
                EditorForm editor = new EditorForm();
                editor.Show();
                this.Hide();
            });
            var btnOpenProject = CreateActionLink("فتح مشروع...", Color.FromArgb(0, 122, 204), () => OpenProjectFile());

            var changePathLink = CreateActionLink("تغيير مجلد المشاريع...", Color.FromArgb(60, 60, 60), () => ChangePath(null, EventArgs.Empty));

            actionsPanel.Controls.Add(btnNewProject, 0, 0);
            actionsPanel.Controls.Add(btnOpenProject, 0, 1);
            actionsPanel.Controls.Add(changePathLink, 0, 2);

            var labelRecent = new Label
            {
                Text = "المشاريع الحديثة",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Padding = new Padding(0, 30, 0, 10),
                Height = 40,
                TextAlign = ContentAlignment.BottomRight,
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                ForeColor = Color.FromArgb(40, 40, 40)
            };

            recentProjectsHintLabel = new Label
            {
                Text = "انقر لفتح المشروع، أو غيّر المسار.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 5, 0, 5),
                TextAlign = ContentAlignment.TopLeft, // محاذاة لليمين
                RightToLeft = RightToLeft.Yes // تأكيد توجيه النص
            };

            recentList = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                ItemHeight = 25,
                RightToLeft = RightToLeft.Yes,
                ForeColor = Color.FromArgb(60, 60, 60)
            };
            recentList.DrawMode = DrawMode.OwnerDrawFixed;
            recentList.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                e.DrawBackground();
                StringFormat sf = new StringFormat();
                sf.FormatFlags = StringFormatFlags.DirectionRightToLeft;
                sf.Alignment = StringAlignment.Far; // محاذاة النص لليمين
                e.Graphics.DrawString(recentList.Items[e.Index].ToString(), e.Font, new SolidBrush(e.ForeColor), e.Bounds, sf);
                e.DrawFocusRectangle();
            };
            recentList.DoubleClick += (s, e) =>
            {
                if (recentList.SelectedItem != null && recentList.SelectedItem.ToString() != "لا توجد مشاريع في هذا المسار حاليًا." && recentList.SelectedItem.ToString() != "المسار المحدد غير موجود أو لا يمكن الوصول إليه.")
                {
                    string selectedFilePath = Path.Combine(projectsPath, recentList.SelectedItem.ToString());
                    OpenFileInEditor(selectedFilePath);
                }
            };

            panel.Controls.Add(recentList);
            panel.Controls.Add(recentProjectsHintLabel);
            panel.Controls.Add(labelRecent);
            panel.Controls.Add(actionsPanel);
            panel.Controls.Add(labelTitle);

            return panel;
        }

        private LinkLabel CreateActionLink(string text, Color linkColor, Action clickAction)
        {
            var link = new LinkLabel
            {
                Text = text,
                Dock = DockStyle.Fill,
                Height = 35,
                LinkColor = linkColor,
                ActiveLinkColor = linkColor,
                VisitedLinkColor = linkColor,
                DisabledLinkColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleLeft, // محاذاة النص لليمين
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                Font = new Font("Segoe UI", 11)
            };
            link.LinkClicked += (s, e) => clickAction?.Invoke();
            return link;
        }

        private Panel CreateMiddlePanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(40)
            };

            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
            };
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));

            var logo = new PictureBox
            {
                Image = File.Exists("logo.png") ? Image.FromFile("logo.png") : null,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(220, 220),
                Anchor = AnchorStyles.None
            };

            var welcomeLabel = new Label
            {
                Text = "أهلاً بك في Codesam",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                Padding = new Padding(0, 20, 0, 0)
            };

            var description = new Label
            {
                Text = "برنامج متكامل لتطوير الأكواد، يوفر بيئة برمجية حديثة ومرنة مع دعم كامل للغة العربية وميزات اخرى.",
                Font = new Font("Segoe UI", 14),
                MaximumSize = new Size(700, 0),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                TextAlign = ContentAlignment.MiddleCenter, // محاذاة النص للوسط
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                ForeColor = Color.FromArgb(70, 70, 70),
                Padding = new Padding(0, 15, 0, 0)
            };

            var btnLaunch = new Button
            {
                Text = "ابدأ البرمجة",
                Width = 260,
                Height = 55,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.None
            };
            btnLaunch.FlatAppearance.BorderSize = 0;
            btnLaunch.Click += (s, e) =>
            {
                EditorForm editor = new EditorForm();
                editor.Show();
                this.Hide();
            };

            tableLayout.Controls.Add(logo, 0, 0);
            tableLayout.SetRowSpan(logo, 2);
            tableLayout.Controls.Add(welcomeLabel, 0, 1);
            tableLayout.Controls.Add(description, 0, 2);
            tableLayout.Controls.Add(btnLaunch, 0, 3);

            panel.Controls.Add(tableLayout);

            return panel;
        }

        private Panel CreateRightPanel()
        {
            var panel = new Panel
            {
                Width = 280,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(248, 248, 253),
                Padding = new Padding(20)
            };

            var labelNews = new Label
            {
                Text = "آخر التحديثات",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.BottomLeft,
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                ForeColor = Color.FromArgb(40, 40, 40),
                Padding = new Padding(0, 0, 0, 10)
            };

            var newsText = new Label
            {
                Text = "• دعم متكامل للعديد من اللغات البرمجية في Codesam\n• أدوات تحليل وتصحيح الأكواد \n• واجهة مستخدم محسّنة لتجربة سلسة\n• المزيد من الميزات قادمة قريبًا!\n\nالمطورون:\n• م/محمد عبده ثابت\n• م/محمد نشوان الفقيه",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes, // تأكيد توجيه النص
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(80, 80, 80)
            };

            panel.Controls.Add(newsText);
            panel.Controls.Add(labelNews);
            return panel;
        }

        private void LoadRecentProjects()
        {
            try
            {
                recentList.Items.Clear();

                if (!Directory.Exists(projectsPath))
                {
                    recentList.Items.Add("المسار المحدد غير موجود أو لا يمكن الوصول إليه.");
                    return;
                }

                // Get files with specific extensions from the selected directory
                var allowedExtensions = new[] { "*.cs", "*.cpp", "*.txt", "*.html", "*.css", "*.js", "*.py" }; // Add more as needed
                List<string> foundItems = new List<string>();

                foreach (var ext in allowedExtensions)
                {
                    foreach (var file in Directory.GetFiles(projectsPath, ext, SearchOption.TopDirectoryOnly))
                    {
                        foundItems.Add(Path.GetFileName(file));
                    }
                }

                if (foundItems.Count == 0)
                {
                    recentList.Items.Add("لا توجد مشاريع أو ملفات في هذا المسار حاليًا.");
                }
                else
                {
                    foundItems.Sort();
                    foreach (var item in foundItems)
                    {
                        recentList.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل المشاريع: {ex.Message}\nيرجى التأكد من صلاحية المسار: {projectsPath}", "خطأ في تحميل المشاريع", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePath(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "اختر المجلد الذي يحتوي على مشاريعك أو ملفاتك";
                dialog.SelectedPath = projectsPath;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    projectsPath = dialog.SelectedPath;
                    LoadRecentProjects();
                }
            }
        }

        private void OpenProjectFile()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "ملفات الكود المدعومة|*.cs;*.cpp;*.txt;*.html;*.css;*.js;*.py|جميع الملفات|*.*";
                openFileDialog.Title = "فتح ملف مشروع";
                openFileDialog.InitialDirectory = projectsPath;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    OpenFileInEditor(openFileDialog.FileName);
                }
            }
        }

        private void OpenFileInEditor(string filePath)
        {
            try
            {
                EditorForm editor = new EditorForm(filePath);
                editor.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}