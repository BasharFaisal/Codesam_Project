// محرر أكواد احترافي باللغة العربية - C# Windows Forms بدون Drag & Drop
// الخطوة 1: إنشاء الواجهة الترحيبية WelcomeForm
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArabicCodeEditor
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WelcomeForm());
        }
    }
}