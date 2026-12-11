using Client.Layout;
using Client.Network.Socket;
using project_qlqa;

namespace Client
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            //Application.Run(new main());
           


            try
            {
                SocketManager.StartAuto();   // tự tìm Server bằng UDP, rồi kết nối TCP + auto reconnect
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thiếu cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                Application.Run(new main());
            }
            finally
            {
                SocketManager.StopAsync().GetAwaiter().GetResult();
            }

        }
    }
}