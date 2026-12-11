namespace ExpenseAPIApplication.Model
{
    public class Category :BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; } = 0;
        public CategoryType CategoryType { get; set; }
        public IEnumerable<Expenses> CategoryExpense { get; set; } = new List<Expenses>();
    }
}
