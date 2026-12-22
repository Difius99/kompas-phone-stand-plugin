namespace PhoneStandPlugin
{
    using System;
    using System.Windows.Forms;

    /// <summary>
    /// Запускает приложение Windows Forms для построения подставки.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает приложение и открывает форму ввода параметров
        /// держателя.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
