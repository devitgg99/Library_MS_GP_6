namespace Library_MS_GP_6.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
        
        public string FullName => $"{FirstName} {LastName}";
    }
}

