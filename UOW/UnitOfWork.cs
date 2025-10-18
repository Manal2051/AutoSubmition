using GovAuto.Repositories.Implementations;
using GovAuto.Repositories.Interfaces;
using MongoDB.Driver;

namespace GovAuto.UOW
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
      
        private readonly IMongoDatabase _database;
        private IClientSessionHandle? _session; // The session handle

        public UnitOfWork( IMongoDatabase database)
        {
           
            _database = database;
            Users = new UserRepository(_database);
            IntakeForms = new IntakeFormRepository(_database);
        }

        public IUserRepository Users { get; private set; }
        public IIntakeFormRepository IntakeForms { get; private set; }

        // Start a new transaction
        public async Task BeginTransactionAsync()
        {
            
            _session.StartTransaction();
        }

        // Commit the transaction
        public async Task CommitAsync()
        {
            if (_session != null && _session.IsInTransaction)
            {
                await _session.CommitTransactionAsync();
            }
        }

        // Abort the transaction
        public async Task AbortAsync()
        {
            if (_session != null && _session.IsInTransaction)
            {
                await _session.AbortTransactionAsync();
            }
        }

        // Dispose the session
        public void Dispose()
        {
            _session?.Dispose();
        }
    }
}