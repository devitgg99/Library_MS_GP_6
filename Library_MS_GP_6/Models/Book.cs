using System;
using System.Collections.Generic;

namespace Library_MS_GP_6.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Barcode { get; set; }
        public int? PublicationYear { get; set; }
        public int TotalCopies { get; set; }
        public int? PublisherId { get; set; }
        
        // Navigation properties
        public string PublisherName { get; set; }
        public List<string> Authors { get; set; } = new List<string>();
        public List<string> Categories { get; set; } = new List<string>();
        
        // Computed
        public int AvailableCopies { get; set; }
    }
}

