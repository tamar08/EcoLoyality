using System.ComponentModel.DataAnnotations;

namespace EcoPoints_version2.Entities
{
    public abstract class BaseLookup
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Code { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Description { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }

    public class UserStatus : BaseLookup { }
    public class AccountStatus : BaseLookup { }
    public class CardStatus : BaseLookup { }
    public class AccountType : BaseLookup { }
    public class OperatorRole : BaseLookup { }
    public class AccumulationUnitType : BaseLookup { }
    public class RedemptionRewardType : BaseLookup { }
    public class TransactionType : BaseLookup { }
    public class TransactionStatus : BaseLookup { }
}