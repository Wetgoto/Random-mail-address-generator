using System;
using System.IO;
using System.Windows.Forms;

namespace TempMail
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            StateStore store;
            try
            {
                store = StateStore.LoadOrCreateDefault();
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is InvalidDataException)
            {
                MessageBox.Show(
                    "无法创建或读取数据文件。\n" + exception.Message,
                    "随机邮箱生成器",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm(store));
        }
    }
}
