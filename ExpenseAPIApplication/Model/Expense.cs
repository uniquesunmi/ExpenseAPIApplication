namespace ExpenseAPIApplication.Model
{
    public class Expenses : BaseEntity
    {
        #region Properities
        public string Title { get; set; } = String.Empty;  
        public string Description { get; set; } = String.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }

        public Category Category { get; set; } = new Category();
        #endregion

    }
}