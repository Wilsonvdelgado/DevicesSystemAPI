namespace DevicesSystem.Application.DTOs.Response
{
    public class ResponseError
    {
        public List<string> ErrorMessage { get; set; } = [];

        public ResponseError(string errorMessage) => ErrorMessage = [errorMessage];

        public ResponseError(List<string> errorMessages)
        {
            ErrorMessage = errorMessages;
        }
    }
}
