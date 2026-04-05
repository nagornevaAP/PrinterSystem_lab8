
namespace PrinterSystem_lab8
{
    public class PrintQueue : Colleague
    {
        private readonly Queue<Document> _items = new Queue<Document>();

        public void EnqueueItem(Document document)
        {
            _items.Enqueue(document);
            Mediator?.Notify(this, "Enqueued", document);
        }

        public Document DequeueItem() => _items.Count > 0 ? _items.Dequeue() : null;
        public bool IsEmpty => _items.Count == 0;
    }
}
