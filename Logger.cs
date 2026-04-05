

namespace PrinterSystem_lab8
{
    public class Logger : Colleague
    {
        public void WriteMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG] {message}");
            Console.ResetColor();
        }
    }
}
