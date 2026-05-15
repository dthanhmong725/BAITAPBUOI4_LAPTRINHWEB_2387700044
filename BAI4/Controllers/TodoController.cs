using Microsoft.AspNetCore.Mvc;
using BAI4.Models;

namespace BAI4.Controllers
{
    public class TodoController : Controller
    {
        // Static list to store todos (mock database)
        private static List<Todo> _todos = new List<Todo>
        {
            new Todo { Id = 1, Title = "Đi chợ", IsCompleted = false },
            new Todo { Id = 2, Title = "Chơi thể thao", IsCompleted = true },
            new Todo { Id = 3, Title = "Chơi game", IsCompleted = false },
            new Todo { Id = 4, Title = "Học bài", IsCompleted = true }
        };

        private static int _nextId = 5;

        // GET: /Todo or /Todo/Index
        public IActionResult Index()
        {
            return View(_todos);
        }

        // GET: /Todo/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Todo todo)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra mã công việc đã tồn tại chưa
                var existingTodo = _todos.FirstOrDefault(t => t.Id == todo.Id);
                if (existingTodo != null)
                {
                    ModelState.AddModelError("Id", "Mã công việc đã tồn tại. Vui lòng nhập mã khác.");
                    return View(todo);
                }
                _todos.Add(todo);
                return RedirectToAction("Index");
            }
            return View(todo);
        }

        // GET: /Todo/Edit/1
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: /Todo/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Todo todo)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra mã công việc mới có trùng với công việc khác không
                var existingTodo = _todos.FirstOrDefault(t => t.Id == todo.Id);
                if (existingTodo != null && existingTodo != todo)
                {
                    ModelState.AddModelError("Id", "Mã công việc đã tồn tại. Vui lòng nhập mã khác.");
                    return View(todo);
                }
                
                var todoToUpdate = _todos.FirstOrDefault(t => t.Id == todo.Id);
                if (todoToUpdate == null)
                {
                    return NotFound();
                }
                todoToUpdate.Title = todo.Title;
                todoToUpdate.IsCompleted = todo.IsCompleted;
                return RedirectToAction("Index");
            }
            return View(todo);
        }

        // GET: /Todo/Details/1
        public IActionResult Details(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // GET: /Todo/Delete/1
        public IActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: /Todo/DeleteConfirmed/1
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                _todos.Remove(todo);
            }
            return RedirectToAction("Index");
        }
    }
}
