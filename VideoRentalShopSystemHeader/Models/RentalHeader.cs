namespace VideoRentalShopSystemHeader.Models
{

    namespace VideoRentalShopSystemHeader.Models
    {

        public class RentalHeaders
        {
            public int RentalHeadersId { get; set; }

            public int CustomerId { get; set; }
            public DateTime RentalDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public string TotalAmount { get; set; }
        }
    }
    public class RentalDetail
    {
        public string RentalDetailId { get; set; }
        public int RentalHeader { get; set; }
        public int MovieId { get; set; }
        public DateTime RentalPrice { get; set; }
        public bool IsReturn { get; set; }
        public DateTime? ReturnDate { get; set; }
    }

}

