namespace SM.Models
{
    public class Mark
    {
        public int Id { get; set; }

        public int StudentId { get; set; }  

        public string Subject { get; set; } 

        public int Score { get; set; }

        public int AssignedById { get; set; }  

        public User Student { get; set; }

        public User AssignedBy { get; set; }
    }
}
