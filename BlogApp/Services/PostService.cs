using BlogApp.Interfaces;
using BlogApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogApp.Services
{
    public class PostService
    {
        private readonly IPostRepository _repo;

        public PostService(IPostRepository repo)
        {
            _repo = repo;
        }

        public async Task<Post> GetPostByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ID");

            var post = await _repo.GetByIdAsync(id);
            if (post == null)
                throw new KeyNotFoundException("Post not found");

            return post;
        }
    }
}
