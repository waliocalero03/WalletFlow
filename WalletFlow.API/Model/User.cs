using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WalletFlow.API.Model
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUser { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
