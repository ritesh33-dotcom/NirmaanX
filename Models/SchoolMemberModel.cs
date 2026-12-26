using System;

namespace NirmaanX.Web.Models
{
    public class SchoolMemberModel
    {
        public int SchoolMemberID { get; set; }
        public int SchoolID { get; set; }
        public int UserID { get; set; }
        public string Designation { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}