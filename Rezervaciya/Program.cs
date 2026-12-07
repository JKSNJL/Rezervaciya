namespace Rezervaciya
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new AppContext());
            //try
            //{
            //    Application.Run(new AppContext());
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString(), "Ошибка");
            //}
        }
    }
}