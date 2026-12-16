namespace task_tracker
{
    public class WorkItem
    {
        private int WorkItemId { get; set; }
        private string Description { get; set; }
        private string Status { get; set; }
        private DateTime CreatedAt { get; set; }
        private DateTime UpdateAt { get; set; }

        public WorkItem(int _WorkItemId, string _Description)
        {
            WorkItemId = _WorkItemId;
            Description = _Description;
            Status = SetStatus(1);
            CreatedAt = DateTime.Today;
            UpdateAt = DateTime.Today;
        }

        public void SetStatus(int option)
        {
            switch (option)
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
                    Console.WriteLine("No valid option");
                    break;
            }
        }

        public void ListWorkItem()
        {
            Console.WriteLine("ID: " + WorkItemId);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Status: " + Status);
            Console.WriteLine("CreatedAt: " + CreatedAt);
            Console.WriteLine("UpdateAt: " + UpdateAt);
        }
    }
}
