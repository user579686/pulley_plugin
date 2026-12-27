namespace Plugin
{
    using System;
    using System.Windows.Forms;

    using Wrapper;

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(new KompasBuilder()));
        }
    }
}
