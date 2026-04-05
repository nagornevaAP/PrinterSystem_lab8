namespace PrinterSystem_lab8
{
    public class Printer : Colleague
    {
        public bool SimulateFailure { get; set; } = false;

        public void StartPrint(Document document)
        {
            Console.WriteLine($" [Принтер] Физическая печать '{document.Title}'...");
            if (SimulateFailure)
            {
                SimulateFailure = false;
                Console.WriteLine($" [Принтер] ОШИБКА печати '{document.Title}'!");
                Mediator?.Notify(this, "PrintFailed", document);
            }
            else
            {
                Console.WriteLine($" [Принтер] Печать '{document.Title}' завершена успешно.");
                Mediator?.Notify(this, "PrintSuccess", document);
            }
        }
    }
}
