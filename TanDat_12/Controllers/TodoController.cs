using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TanDat_12.Models;

namespace TanDat_12.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> _todos = new List<TodoItem>
        {
            new TodoItem { Id = 1, Name = "Đi chợ", IsCompleted = true },
            new TodoItem { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
            new TodoItem { Id = 3, Name = "Chơi game", IsCompleted = false },
            new TodoItem { Id = 4, Name = "Học bài", IsCompleted = true }
        };

        // GET: Todo
        public IActionResult Index()
        {
            return View(_todos);
        }

        // GET: Todo/Details/5
        public IActionResult Details(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // GET: Todo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem todo)
        {
            if (ModelState.IsValid)
            {
                if (_todos.Any(t => t.Id == todo.Id))
                {
                    ModelState.AddModelError("Id", "Mã công việc đã tồn tại.");
                    return View(todo);
                }
                _todos.Add(todo);
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }

        // GET: Todo/Edit/5
        public IActionResult Edit(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TodoItem todo)
        {
            if (id != todo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingTodo = _todos.FirstOrDefault(t => t.Id == id);
                if (existingTodo != null)
                {
                    existingTodo.Name = todo.Name;
                    existingTodo.IsCompleted = todo.IsCompleted;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }

        // GET: Todo/Delete/5
        public IActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: Todo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                _todos.Remove(todo);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
