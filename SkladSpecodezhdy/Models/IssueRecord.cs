using System;

namespace SkladSpecodezhdy.Models
{
    public class IssueRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int ClothingItemId { get; set; }
        public DateTime IssueDate { get; set; }
        public int Quantity { get; set; }
        public DateTime? ReturnDate { get; set; } // null – не возвращено

        // Для удобного отображения в таблицах
        public string EmployeeName { get; set; }
        public string ClothingName { get; set; }
    }
}