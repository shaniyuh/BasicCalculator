using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmBasicCalculator());
        }
    }
}