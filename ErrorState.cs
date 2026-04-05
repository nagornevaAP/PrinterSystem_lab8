namespace PrinterSystem_lab8
{
    public class ErrorState : IDocumentState
    {
        public void Print(Document d) => Console.WriteLine($"[FSM: Error] Печать невозможна для '{d.Title}'. Сначала сбросьте.");
        public void AddToQueue(Document d) => Console.WriteLine($"[FSM: Error] Нельзя добавить '{d.Title}'. Сначала сбросьте.");
        public void CompletePrinting(Document d) => Console.WriteLine("[FSM: Error] Ошибка не устранена");
        public void FailPrinting(Document d) => Console.WriteLine("[FSM: Error] Уже в состоянии ошибки");
        public void Reset(Document d)
        {
            d.SetState(new NewState());
            Console.WriteLine($"[FSM: Error → New] '{d.Title}' сброшен и готов к повторной печати");
        }
    }
}
