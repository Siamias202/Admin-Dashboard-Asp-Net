using System.Net;

namespace AdminLte.Demo.Application.Common.Exceptions
{
    public sealed class NotFoundException : ApiException
    {
        public NotFoundException(string message) : base(HttpStatusCode.NotFound, message) { }
    }
}

