using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.classes
{
    internal class TodoList
    {
        private string[] tasks;
        public string[] taskNames;
        private int count;

        public TodoList(int capacity)
        {
            tasks = new string[capacity];
        }
        public int Count => count;

        #region First Indexer
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < tasks.Length)
                {
                    return tasks[index];
                }
                return "Not Found";
            }
            set
            {
                if (index >= 0 && index < tasks.Length)
                {
                    if (tasks[index] is null)
                        count++;
                    tasks[index] = value;
                }
                else
                {
                    Console.WriteLine($"index: {index}, Out of range");
                }
            }
        }
        #endregion

        #region second indexer
        public string this[string taskName]
        {
            get
            {
                foreach (var task in taskNames)
                {
                    if (task == taskName)
                    {
                        return taskName;
                    }
                    ;
                }
                return "Not Found";
            }
        }
        #endregion
    }
}
