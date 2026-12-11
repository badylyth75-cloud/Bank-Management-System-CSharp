using Bank.Domain.Entities;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IPersonRepository
    {
        Task<Person?> GetByIdAsync(int personId);

        Task AddAsync(Person person);

        void Update(Person person);
    }
}