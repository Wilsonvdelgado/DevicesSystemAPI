using System.Net;

namespace DevicesSystem.Exception
{
    public class NotFoundException(string message) : DevicesSystemException(message)
    {
        public override int StatusCode => (int)HttpStatusCode.NotFound;

        public override List<string> GetErrors()
        {
            return [Message];
        }
    }
}
