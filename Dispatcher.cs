namespace PrinterSystem_lab8
{
    public class Dispatcher : Colleague
    {
        public void CommandProcessQueue()
        {
            Console.WriteLine("[Диспетчер] Команда: обработать очередь");
            Mediator?.Notify(this, "ProcessQueue");
        }
    }
}
