using BasicDBManager.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace BasicDBManager.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        // Repository properties
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }

        // Transaction management
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();

        // State management
        void DetachAllEntities();
        bool HasActiveTransaction { get; }
    }
}
