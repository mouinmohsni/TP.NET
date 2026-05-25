namespace MovieAppTp4.Models;
using System.ComponentModel.DataAnnotations;


public class Customer
{
    public int Id { get ;set ; } 
    [Required]
    public required string  Name { get ; set ; }

    public int MembershipTypeId { get; set; }
        
        
    public MembershipType? MembershipType { get; set; }

    ICollection<MovieCustomer>? MovieCustomers { get; set; }
   
}