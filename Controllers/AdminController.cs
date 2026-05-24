using BlogV1.Data;
using BlogV1.Models;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly BlogDbContext _context;

        public AdminController(BlogDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel();

            dashboard.TotalBlogCount = _context.Blogs.Count();

            dashboard.TotalViewCount = _context.Blogs
                .Sum(x => (int?)x.ViewCount) ?? 0;

            dashboard.TotalCommentCount = _context.Comments.Count();

            dashboard.TodayCommentCount = _context.Comments
                .Count(x => x.PublishDate.Date == DateTime.Now.Date);

            dashboard.MostViewedBlog = _context.Blogs
                .OrderByDescending(x => x.ViewCount)
                .FirstOrDefault() ?? new Blog { Name = "Henüz yok" };

            dashboard.LatestBlog = _context.Blogs
                .OrderByDescending(x => x.PublishDate)
                .FirstOrDefault() ?? new Blog { Name = "Henüz yok" };

            var mostCommentedBlogId = _context.Comments
                .GroupBy(x => x.BlogId)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            dashboard.MostCommentedBlog = _context.Blogs
                .FirstOrDefault(x => x.Id == mostCommentedBlogId)
                ?? new Blog { Name = "Henüz yok" };

            return View(dashboard);
        }

        public IActionResult Blogs()
        {
            var blogs = _context.Blogs.ToList();
            return View(blogs);
        }

        public IActionResult EditBlog(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(x => x.Id == id);

            if (blog == null)
                return RedirectToAction("Blogs");

            return View(blog);
        }

        [HttpPost]
        public IActionResult EditBlog(Blog model)
        {
            var blog = _context.Blogs.FirstOrDefault(x => x.Id == model.Id);

            if (blog == null)
                return RedirectToAction("Blogs");

            blog.Name = model.Name;
            blog.Description = model.Description;
            blog.Tags = model.Tags;
            blog.ImageUrl = model.ImageUrl;

            _context.SaveChanges();

            return RedirectToAction("Blogs");
        }

        public IActionResult DeleteBlog(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(x => x.Id == id);

            if (blog == null)
                return RedirectToAction("Blogs");

            _context.Blogs.Remove(blog);
            _context.SaveChanges();

            return RedirectToAction("Blogs");
        }

        public IActionResult ToggleStatus(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(x => x.Id == id);

            if (blog == null)
                return RedirectToAction("Blogs");

            blog.Status = blog.Status == 1 ? 0 : 1;
            _context.SaveChanges();

            return RedirectToAction("Blogs");
        }

        public IActionResult CreateBlog()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBlog(Blog model)
        {
            model.PublishDate = DateTime.Now;
            model.Status = 1;

            _context.Blogs.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Blogs");
        }

        public IActionResult Comments(int? blogId)
        {
            var comments = blogId == null
                ? _context.Comments.ToList()
                : _context.Comments.Where(x => x.BlogId == blogId).ToList();

            return View(comments);
        }

        public IActionResult DeleteComment(int id)
        {
            var comment = _context.Comments.FirstOrDefault(x => x.Id == id);

            if (comment == null)
                return RedirectToAction("Comments");

            var blog = _context.Blogs.FirstOrDefault(b => b.Id == comment.BlogId);

            if (blog != null && blog.CommentCount > 0)
                blog.CommentCount -= 1;

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return RedirectToAction("Comments");
        }

        public IActionResult Contact()
        {
            return View(new List<Contact>());
        }
    }
}