namespace VideoRentalShopSystemHeader.Models
{
    
    
        public class Customers
        {
            public int CustomersId { get; set; }
            required
            public string FirstName { get; set; }
            required
            public string LastName   { get; set; }
            required
            public string Email   { get; set; }
            required
            public string PhoneNumber   { get; set; }
            required
            public DateTime DateOfBirth   { get; set; }
            required
            public string MembershipStartDate { get; set; }
            required
            public bool IsActivateMember{ get; set; }
        }
    }

