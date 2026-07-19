using System.Net;

namespace AdminLte.Demo.Application.Common.Exceptions
{
    public sealed class ExternalServiceException : ApiException
    {
        public ExternalServiceException(string message, HttpStatusCode statusCode = HttpStatusCode.BadGateway)
            : base(statusCode, message)
        {
        }
    }
}

