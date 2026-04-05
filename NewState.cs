
namespace PrinterSystem_lab8
{
    public class NewState : IDocumentState
    {
        public void Print(Document d)
        {
            Console.WriteLine($"[FSM: New] Запрос печати '{d.Title}'");
            d.Mediator?.Notify(d, "RequestPrint", d);
        }
        public void AddToQueue(Document d)
        {
            Console.WriteLine($"[FSM: New] Добавление '{d.Title}' в очередь");
            d.Mediator?.Notify(d, "AddToQueue", d);
        }
        public void CompletePrinting(Document d) => Console.WriteLine("[FSM: New] Документ ещё не печатался");
        public void FailPrinting(Document d) => Console.WriteLine("[FSM: New] Нет ошибки");
        public void Reset(Document d) => Console.WriteLine("[FSM: New] Уже в начальном состоянии");
    }
}
