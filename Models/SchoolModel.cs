using System;

namespace NirmaanX.Web.Models
{
    public class SchoolModel
    {
        public int SchoolID { get; set; }
        public string UDISECode { get; set; }
        public string SchoolName { get; set; }
        public string SchoolType { get; set; }
        public string Address { get; set; }
        public string VillageOrCity { get; set; }
        public string Taluka { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string ContactNumber { get; set; }
        public string VerificationStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; }
    }
}