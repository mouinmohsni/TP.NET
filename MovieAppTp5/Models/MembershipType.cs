using System.ComponentModel.DataAnnotations;

namespace MovieAppTp5.Models
{
    public class MembershipType
    {
        public int Id { get; set; }
        
        [Required]
        public required  string Name { get; set; }
        
        public double SignUpFee { get; set; }
        public int DurationInMonth { get; set; }
        public double DiscountRate { get; set; }

        // Propriété de navigation : Un type d'abonnement concerne plusieurs clients
        public ICollection<Customer>? Customers { get; set; }
    }
}
