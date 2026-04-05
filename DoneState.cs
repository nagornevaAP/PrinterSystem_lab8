namespace PrinterSystem_lab8
{
    public class DoneState : IDocumentState
    {
        public void Print(Document d) => Console.WriteLine($"[FSM: Done] '{d.Title}' уже напечатан");
        public void AddToQueue(Document d) => Console.WriteLine($"[FSM: Done] Нельзя добавить напечатанный документ");
        public void CompletePrinting(Document d) => Console.WriteLine("[FSM: Done] Уже в финальном состоянии");
        public void FailPrinting(Document d) => Console.WriteLine("[FSM: Done] Уже напечатан");
        public void Reset(Document d) => Console.WriteLine("[FSM: Done] Финальное состояние — сброс невозможен");
    }
}
