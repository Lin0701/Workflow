namespace WebConsole.Infrastructure.Codes
{
    public interface IProcessBlock
    {
        event Action? OnStart;
        event Action? OnEnd;

        void Start();
        void End();
    }


    public class ProcessBlock : IProcessBlock
    {
        public event Action? OnStart;
        public event Action? OnEnd;

        public void Start()
        {
            OnStart?.Invoke();
        }
        public void End()
        {
            OnEnd?.Invoke();
        }
    }
}
