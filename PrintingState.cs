namespace PrinterSystem_lab8
{
    public class PrintingState : IDocumentState
    {
        public void Print(Document d) => Console.WriteLine("[FSM: Printing] Уже печатается");
        public void AddToQueue(Document d) => Console.WriteLine("[FSM: Printing] Нельзя добавить во время печати");
        public void CompletePrinting(Document d)
        {
            d.SetState(new DoneState());
            Console.WriteLine($"[FSM: Printing → Done] '{d.Title}' успешно напечатан");
        }
        public void FailPrinting(Document d)
        {
            d.SetState(new ErrorState());
            Console.WriteLine($"[FSM: Printing → Error] Ошибка при печати '{d.Title}'");
        }
        public void Reset(Document d) => Console.WriteLine("[FSM: Printing] Сброс невозможен");
    }
}
