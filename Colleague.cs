namespace PrinterSystem_lab8
{
    public abstract class Colleague
    {
        public IMediator Mediator { get; private set; }
        public void SetMediator(IMediator mediator) => Mediator = mediator;
    }
}
