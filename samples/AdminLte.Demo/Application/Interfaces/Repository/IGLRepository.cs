using AdminLte.Demo.Domain.Entity;

namespace AdminLte.Demo.Application.Interfaces.Repository
{
    public interface IGLRepository
    {
        Task BulkInsertAsync(
        IEnumerable<GLTransaction> transactions);
    }
}
