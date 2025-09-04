using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces {
    public interface IAuthorRepository {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task<Author> AddAsync(Author author);
        Task<Author> UpdateAsync(int id, Author author);
        Task DeleteAsync(int id);
    }
}
