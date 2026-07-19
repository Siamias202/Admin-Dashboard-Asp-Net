using System.Net;

namespace AdminLte.Demo.Application.Common.Exceptions
{
    public sealed class ConflictException : ApiException
    {
        public ConflictException(string message) : base(HttpStatusCode.Conflict, message) { }
    }
}

