using System.Data;

namespace AdminLte.Demo.Application.Interfaces.Repository;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}