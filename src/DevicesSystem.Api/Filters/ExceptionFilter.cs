using DevicesSystem.Application;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Exception;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DevicesSystem.Api.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is DevicesSystemException)
            {
                HandleProjectException(context);
            }
            else
            {
                ThrowUnknowException(context);
            }
        }


        private void HandleProjectException(ExceptionContext context)
        {

            var cashFlowException = (DevicesSystemException)context.Exception;
            var errorResponse = new ResponseError(cashFlowException.GetErrors());
            context.HttpContext.Response.StatusCode = cashFlowException.StatusCode;
            context.Result = new ObjectResult(errorResponse);
        }

        private void ThrowUnknowException(ExceptionContext context)
        {
            var errorResponse = new ResponseError(AppMessages.UNKNOWN_ERROR);
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(errorResponse);
        }
    }
}
