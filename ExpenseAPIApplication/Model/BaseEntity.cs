using System.ComponentModel.DataAnnotations;

namespace ExpenseAPIApplication.Model
{
    public abstract class BaseEntity
    {
        #region properties
        [Key]
        public Guid Id { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }
        #endregion
    }
}
