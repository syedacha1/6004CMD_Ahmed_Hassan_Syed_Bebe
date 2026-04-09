using SQLite;
using FinanceApp.Models;

namespace FinanceApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        async Task Init()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MyFinance.db3");

            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Transaction>();
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            await Init();
            return await _database!.Table<Transaction>().OrderByDescending(x => x.Date).ToListAsync();
        }

        public async Task<int> SaveTransactionAsync(Transaction transaction)
        {
            await Init();

            if(transaction.Id !=0)
            {
                return await _database!.UpdateAsync(transaction);
            }
            else
            {
                 return await _database!.InsertAsync(transaction);
            }
           
        }

        public async Task<int> DeleteTransactionAsync(Transaction transaction)
        {
            await Init();
            return await _database!.DeleteAsync(transaction);
        }
    }
}