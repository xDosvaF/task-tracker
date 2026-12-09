namespace TaskTracker
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Hola Mundo");
        }
    }

    public class MyTask
    {
        private int TaskId { get; set; }
        private string? Description { get; set; }
        private string? Status { get; set; }
        private DateTime CreatedAt { get; set; }
        private DateTime UpdateAt { get; set; }

        public MyTask(int _TaskId, string? _Description)
        {
            TaskId = _TaskId;
            Description = _Description;
            SetStatus(1);
            CreatedAt = DateTime.Today;
            UpdateAt = DateTime.Today;
        }

        public void SetStatus(int state)
        {
            switch (state)
            {
                case 1:
                    Status = "todo";
                    break;
                case 2:
                    Status = "in-progress";
                    break;
                case 3:
                    Status = "done";
                    break;
                default:
                    Console.WriteLine("Escribe una opción válida");
                    break;
            }
        }

        public void ShowTask()
        {
            Console.WriteLine("id: " + TaskId);
            Console.WriteLine("description: " + Description);
            Console.WriteLine("status: " + Status);
            Console.WriteLine("createdAt: " + CreatedAt);
            Console.WriteLine("updateAt: " + UpdateAt);
        }
    }
}
