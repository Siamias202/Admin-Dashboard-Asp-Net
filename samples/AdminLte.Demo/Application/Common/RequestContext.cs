using AdminLte.Demo.Application.Interfaces;

namespace AdminLte.Demo.Application.Common;

public sealed class RequestContext : IRequestContext
{
    public string RequestId { get; set; } = string.Empty;
    public string ClientIp { get;  set; } = string.Empty;
}