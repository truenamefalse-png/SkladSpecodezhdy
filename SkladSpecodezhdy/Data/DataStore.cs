using System;
using System.Collections.ObjectModel;
using System.Linq;
using SkladSpecodezhdy.Models;

namespace SkladSpecodezhdy.Data
{
    public static class DataStore
    {
        public static ObservableCollection<ClothingItem> ClothingItems { get; } = new ObservableCollection<ClothingItem>();
        public static ObservableCollection<Employee> Employees { get; } = new ObservableCollection<Employee>();
        public static ObservableCollection<IssueRecord> IssueRecords { get; } = new ObservableCollection<IssueRecord>();

        private static int _clothId = 1;
        private static int _empId = 1;
        private static int _issueId = 1;

        public static void AddClothing(ClothingItem item)
        {
            item.Id = _clothId++;
            ClothingItems.Add(item);
        }

        public static void AddEmployee(Employee emp)
        {
            emp.Id = _empId++;
            Employees.Add(emp);
        }

        public static void AddIssue(IssueRecord issue)
        {
            var cloth = ClothingItems.FirstOrDefault(c => c.Id == issue.ClothingItemId);
            if (cloth == null || cloth.Quantity < issue.Quantity)
            {
                throw new InvalidOperationException("Недостаточно товара на складе");
            }

            cloth.Quantity -= issue.Quantity;
            issue.Id = _issueId++;
            IssueRecords.Add(issue);
        }

        public static void ReturnIssue(int issueId)
        {
            var issue = IssueRecords.FirstOrDefault(i => i.Id == issueId);
            if (issue == null || issue.ReturnDate != null)
                return;

            var cloth = ClothingItems.FirstOrDefault(c => c.Id == issue.ClothingItemId);
            if (cloth != null)
                cloth.Quantity += issue.Quantity;

            issue.ReturnDate = DateTime.Now;
        }

        // Дополнительные методы обновления/удаления
        public static void UpdateClothing(ClothingItem updated)
        {
            var existing = ClothingItems.FirstOrDefault(c => c.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Size = updated.Size;
                existing.Quantity = updated.Quantity;
                existing.Norm = updated.Norm;
            }
        }

        public static void DeleteClothing(int id)
        {
            var item = ClothingItems.FirstOrDefault(c => c.Id == id);
            if (item != null) ClothingItems.Remove(item);
        }

        public static void UpdateEmployee(Employee updated)
        {
            var existing = Employees.FirstOrDefault(e => e.Id == updated.Id);
            if (existing != null)
            {
                existing.FullName = updated.FullName;
                existing.Position = updated.Position;
                existing.Department = updated.Department;
            }
        }

        public static void DeleteEmployee(int id)
        {
            var emp = Employees.FirstOrDefault(e => e.Id == id);
            if (emp != null) Employees.Remove(emp);
        }
    }
}