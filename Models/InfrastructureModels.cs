using System;
using System.Collections.Generic;

namespace NirmaanX.Web.Models
{
    public sealed class RequirementSchoolOption
    {
        public int SchoolID { get; set; }
        public string SchoolName { get; set; }
        public bool CanWrite { get; set; }
    }
    public sealed class RequirementCategoryModel
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
    }
    public sealed class FacilityAssessmentModel
    {
        public int AssessmentID { get; set; }
        public int SchoolID { get; set; }
        public string FacilityName { get; set; }
        public string ConditionDescription { get; set; }
        public string ConditionStatus { get; set; }
        public int AssessedBy { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string Remarks { get; set; }
    }
    public sealed class InfrastructureRequirementModel
    {
        public int RequirementID { get; set; }
        public int SchoolID { get; set; }
        public int CategoryID { get; set; }
        public int SubmittedBy { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Severity { get; set; }
        public string Urgency { get; set; }
        public int BeneficiaryCount { get; set; }
        public string RequirementStatus { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; }
        public string SchoolName { get; set; }
        public string CategoryName { get; set; }
    }
    public sealed class RequirementEvidenceModel
    {
        public int EvidenceID { get; set; }
        public int RequirementID { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSizeBytes { get; set; }
        public int UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }
        public string Description { get; set; }
    }
    public sealed class RequirementHistoryModel
    {
        public int HistoryID { get; set; }
        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public int ChangedBy { get; set; }
        public string Remarks { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
