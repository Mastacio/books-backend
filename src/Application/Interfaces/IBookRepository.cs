using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces {
    public interface IBookRepository {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book);
        Task<Book> UpdateAsync(int id, Book book);
        Task DeleteAsync(int id);
    }
}
