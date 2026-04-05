namespace PrinterSystem_lab8
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Система управления печатью (State + Mediator) ===\n");

            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var dispatcher = new Dispatcher();
            var mediator = new PrintSystemMediator(printer, queue, logger);
            dispatcher.SetMediator(mediator);

            var doc1 = new Document("Отчет.pdf");
            var doc2 = new Document("Счет.docx");
            var doc3 = new Document("Презентация.pptx");

            doc1.SetMediator(mediator); doc1.AddToQueue();
            doc2.SetMediator(mediator); doc2.AddToQueue();
            doc3.SetMediator(mediator); doc3.AddToQueue();

            Console.WriteLine("\n=== СЦЕНАРИЙ 1: Успешная печать ===");
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n=== СЦЕНАРИЙ 2: Ошибка принтера ===");
            printer.SimulateFailure = true;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n=== Восстановление после ошибки ===");
            doc2.Reset(); 
            doc2.AddToQueue(); 
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n=== Печать оставшегося документа ===");
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n=== Проверка финального состояния (Done) ===");
            doc1.Print(); 

            Console.WriteLine("\nПрограмма завершена. Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}
