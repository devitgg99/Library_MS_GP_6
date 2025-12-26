using System;

namespace Library_MS_GP_6.Models
{
    public class Borrow
    {
        public int BorrowId { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        
        // Navigation display
        public string BookTitle { get; set; }
        public string BookBarcode { get; set; }
        public string MemberName { get; set; }
        
        public bool IsOverdue => ReturnDate == null && DateTime.Today > DueDate;
        public bool IsReturned => ReturnDate.HasValue;
        
        public string Status
        {
            get
            {
                if (IsReturned) return "Returned";
                if (IsOverdue) return "Overdue";
                return "Borrowed";
            }
        }
    }
}

