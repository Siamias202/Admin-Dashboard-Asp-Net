namespace AdminLte.Demo.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<int> InsertAsync(T entity);
    }
}
