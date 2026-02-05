using System;

namespace TechnoSystemsRentalApp.Models
{
    public class Request
    {
        public int Id { get; set; }
        public int TarifId { get; set; }
        public string TarifName { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public DateTime Date { get; set; }
        public int RequestStatusId { get; set; }
        public string RequestStatusName { get; set; }
        public int LicenseCount { get; set; }
        public decimal FullPrice { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public class RequestStatus
    {
        public const int NEW = 1;
        public const int IN_PROCESS = 2;
        public const int CONFIRMED = 3;
        public const int REJECTED = 4;
        public const int COMPLETED = 5;
    }
}