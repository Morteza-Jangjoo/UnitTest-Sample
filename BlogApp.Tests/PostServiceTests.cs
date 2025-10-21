using Xunit;
using Moq;
using System.Threading.Tasks;
using System.Collections.Generic;
using FluentAssertions;
using BlogApp.Interfaces;
using BlogApp.Models;
using BlogApp.Services;

namespace BlogApp.Tests
{
    public class PostServiceTests
    {
        [Fact]
        public async Task GetPostByIdAsync_ShouldReturnPost_WhenIdIsValid()
        {
            var mockRepo = new Mock<IPostRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(1))
                    .ReturnsAsync(new Post { Id = 1, Title = "Test Post" });

            var service = new PostService(mockRepo.Object);
            var result = await service.GetPostByIdAsync(1);

            result.Should().NotBeNull();
            result.Title.Should().Be("Test Post");
        }

        [Fact]
        public async Task GetPostByIdAsync_ShouldThrowArgumentException_WhenIdIsInvalid()
        {
            var mockRepo = new Mock<IPostRepository>();
            var service = new PostService(mockRepo.Object);

            Func<Task> act = async () => await service.GetPostByIdAsync(0);
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("Invalid ID");
        }

        [Fact]
        public async Task GetPostByIdAsync_ShouldThrowKeyNotFoundException_WhenPostNotFound()
        {
            var mockRepo = new Mock<IPostRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(2))
                    .ReturnsAsync((Post?)null);

            var service = new PostService(mockRepo.Object);

            Func<Task> act = async () => await service.GetPostByIdAsync(2);
            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Post not found");
        }
    }
}
