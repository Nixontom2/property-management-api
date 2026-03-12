namespace PropertyManagementAPI.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string OwnerName { get; set; }
        public string Address { get; set; }
        public string Suburb { get; set; }
        public decimal PropertyValue { get; set; }
        public decimal AnnualRates { get; set; }
        public string Status { get; set; }
    }
}
