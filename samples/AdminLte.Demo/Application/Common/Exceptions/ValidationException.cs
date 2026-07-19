using System.Net;

namespace AdminLte.Demo.Application.Common.Exceptions
{
    public sealed class ValidationException : ApiException
    {
        public ValidationException(string message) : base(HttpStatusCode.BadRequest, message) { }
    }
}

