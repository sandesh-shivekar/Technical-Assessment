namespace Technical_Assessment.Models
{
    public class TaskDetailed
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string assignedTo { get; set; }


        public DateTime DueDate { get; set; }

        public string priority { get; set; }

        public string status { get; set; }

    }
}
