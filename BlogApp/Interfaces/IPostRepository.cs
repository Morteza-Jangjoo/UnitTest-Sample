using BlogApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogApp.Interfaces
{
    public interface IPostRepository
    {
        Task<Post?> GetByIdAsync(int id);
        Task<List<Post>> GetAllAsync();
    }
}
