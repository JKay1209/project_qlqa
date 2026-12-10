using Client.Layout;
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
            Application.Run(new TableSelectionForm());
        }
    }
}