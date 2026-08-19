using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WalletFlow.API.Model
{
    public class Expense
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdExpense { get; set; }
        public required string Description { get; set; }
        public required double Amount { get; set; }
        public required DateTime Date { get; set; }
        public required int IdUser { get; set; }
        public virtual User? User { get; set; }
    }
}
