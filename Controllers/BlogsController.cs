using BlogV1.Data;
using BlogV1.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    public class BlogsController : Controller
    {
        private readonly BlogDbContext _context;

        public BlogsController(BlogDbContext context)
        {
            _context = context;
        }

        // /Blogs/Index?q=...
        public IActionResult Index(string q)
        {
            var query = _context.Blogs.Where(x => x.Status == 1);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();

                query = query.Where(x =>
                    (x.Name != null && x.Name.Contains(q)) ||
                    (x.Description != null && x.Description.Contains(q)) ||
                    (x.Tags != null && x.Tags.Contains(q))
                );

                ViewBag.Search = q; // inputta yazı kalsın
            }
            else
            {
                ViewBag.Search = "";
            }

            var blogs = query
                .OrderByDescending(x => x.PublishDate)
                .ToList();

            return View(blogs);
        }

        public IActionResult Details(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(x => x.Id == id);

            if (blog == null)
                return RedirectToAction("Index");

            blog.ViewCount += 1;
            _context.SaveChanges();

            var comments = _context.Comments
                .Where(x => x.BlogId == id)
                .OrderByDescending(x => x.PublishDate)
                .ToList();

            ViewBag.Comments = comments;

            return View(blog);
        }

        [HttpPost]
        public IActionResult CreateComment(Comment model)
        {
            if (model == null || model.BlogId <= 0)
                return RedirectToAction("Index");

            model.PublishDate = DateTime.Now;

            _context.Comments.Add(model);

            var blog = _context.Blogs.FirstOrDefault(x => x.Id == model.BlogId);
            if (blog != null)
            {
                blog.CommentCount += 1;
            }

            _context.SaveChanges();
            return RedirectToAction("Details", new { id = model.BlogId });
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateContact(Contact model)
        {
            if (model == null)
                return RedirectToAction("Contact");

            model.CreatedAt = DateTime.Now;
            _context.Contacts.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Support()
        {
            return View();
        }
    }
}