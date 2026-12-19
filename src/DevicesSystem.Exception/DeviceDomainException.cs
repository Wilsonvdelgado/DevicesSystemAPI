using System.Net;

namespace DevicesSystem.Exception
{
    public class DeviceDomainException : DevicesSystemException
    {
        public DeviceDomainException(string message) : base(message)
        {
           
        }

        public override int StatusCode => (int) HttpStatusCode.Conflict;

        public override List<string> GetErrors()
        {
            return [Message];
        }
    }
}
