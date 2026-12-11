using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Persistence
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();

        Task<IAppTransaction> BeginTransactionAsync();
    }

    public interface IAppTransaction : IAsyncDisposable
    {
        Task CommitAsync();

        Task RollbackAsync();
    }
}