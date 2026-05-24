using FaultBlogSystem.Data;
using FaultBlogSystem.Models;
using FaultBlogSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class BlogService(ApplicationDbContext dbContext)
{
    public Task<List<Blog>> GetRecentAsync(int? take = null)
    {
        var query = dbContext.Blogs
            .AsNoTracking()
            .Include(blog => blog.CreatedByUser)
            .Include(blog => blog.BlogResponses)
            .OrderByDescending(blog => blog.CreatedAt)
            .AsQueryable();

        return (take.HasValue ? query.Take(take.Value) : query).ToListAsync();
    }

    public Task<Blog?> GetDetailsAsync(int id) =>
        dbContext.Blogs
            .AsNoTracking()
            .Include(blog => blog.CreatedByUser)
            .Include(blog => blog.BlogResponses.OrderByDescending(response => response.CreatedAt))
                .ThenInclude(response => response.User)
            .SingleOrDefaultAsync(blog => blog.Id == id);

    public async Task<Blog> CreateAsync(BlogCreateViewModel model, int userId)
    {
        var blog = new Blog
        {
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };
        dbContext.Blogs.Add(blog);
        await dbContext.SaveChangesAsync();
        return blog;
    }

    public async Task<bool> AddCommentAsync(int blogId, BlogCommentViewModel model, int userId)
    {
        if (!await dbContext.Blogs.AnyAsync(blog => blog.Id == blogId))
        {
            return false;
        }

        dbContext.BlogResponses.Add(new BlogResponse
        {
            BlogId = blogId,
            UserId = userId,
            Content = model.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var blog = await dbContext.Blogs.FindAsync(id);
        if (blog is null)
        {
            return false;
        }

        dbContext.Blogs.Remove(blog);
        await dbContext.SaveChangesAsync();
        return true;
    }
}
