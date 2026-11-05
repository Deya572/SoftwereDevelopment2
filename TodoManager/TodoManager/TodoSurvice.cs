using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager
{
    internal class TodoService
    {
        private readonly TodoStorage storage;

        public TodoService(TodoStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<TodoItem> GetAll()
        {
            return storage.Todos;
        }

        public TodoItem FindById(int id)
        {

            foreach (TodoItem t in storage.Todos)
            {
                if (t.Id == id)
                {
                    return t;
                }
            }

            return null;

        }
        public void Add(string title, string description, DateTime dueDate)
        {
            TodoItem todoItem = new TodoItem(storage.NextId, title, description, dueDate);
            storage.Todos.Add(todoItem);
            storage.NextId++;
        }

        public void Complite(int id)
        {
            TodoItem completedTask = FindById(id);


            if (completedTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            completedTask.Completed();
        }
        public void Delete(int id)
        {
            TodoItem deleteTask = FindById(id);

            if (deleteTask == null)
                throw new ArgumentException("Nqma takava zadacha sus takova Id");
            storage.Todos.Remove(deleteTask);
        }
    }
}

