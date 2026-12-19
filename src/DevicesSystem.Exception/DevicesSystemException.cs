namespace DevicesSystem.Exception
{
    public abstract class DevicesSystemException(string message) : SystemException(message)
    {
        public abstract int StatusCode { get; }

        public abstract List<string> GetErrors();
       
    }
}
