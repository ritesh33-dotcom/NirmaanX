using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using NirmaanX.Web.DAL;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.BLL
{
    public sealed class RequirementValidationException : Exception
    {
        public RequirementValidationException(string message) : base(message) { }
    }
    public sealed class InfrastructureRequirementsBLL
    {
        private readonly InfrastructureRequirementsDAL dal = new InfrastructureRequirementsDAL();
        public const int MaxEvidenceBytes = 2 * 1024 * 1024;
        public static readonly string[] Conditions = {"Good","NeedsRepair","NonFunctional","Unavailable","Unsafe"};
        public static readonly string[] Severities = {"Low","Medium","High","Critical"};
        public static readonly string[] Urgencies = {"Low","Medium","High","Immediate"};
        private static void Actor(int actor) { if(actor<=0) throw new RequirementValidationException("Please sign in again."); }
        private static string Required(string text,int max,string label)
        {
            text=(text??"").Trim();
            if(text.Length==0 || text.Length>max)throw new RequirementValidationException(label+" is required and must be at most "+max+" characters.");
            return text;
        }
        private static string Optional(string text,int max,string label)
        {
            text=(text??"").Trim();if(text.Length>max)throw new RequirementValidationException(label+" must be at most "+max+" characters.");
            return text.Length==0?null:text;
        }
        private static void Choice(string val,string[] permitted,string label)
        { if(!permitted.Contains(val,StringComparer.Ordinal)) throw new RequirementValidationException("Choose a valid "+label+"."); }
        private static void ValidID(int id){if(id<=0)throw new RequirementValidationException("Choose a valid record.");}
        private static void ValidVersion(byte[] version){if(version==null||version.Length!=8)throw new RequirementValidationException("Reload the requirement before making changes.");}
        public List<RequirementSchoolOption> GetSchools(int actor){Actor(actor);return dal.GetSchools(actor);}
        public bool CanRead(int actor,int schoolId){Actor(actor);ValidID(schoolId);return dal.CanAccessSchool(actor,schoolId,false);}
        public bool CanWrite(int actor,int schoolId){Actor(actor);ValidID(schoolId);return dal.CanAccessSchool(actor,schoolId,true);}
        public List<RequirementCategoryModel> GetCategories(int actor){Actor(actor);return dal.GetCategories(actor);}
        public List<FacilityAssessmentModel> GetAssessments(int actor,int schoolId){Actor(actor);ValidID(schoolId);return dal.GetAssessments(actor,schoolId);}
        public int AddAssessment(int actor,FacilityAssessmentModel m)
        {
            Actor(actor);if(m==null)throw new RequirementValidationException("Complete the assessment form.");ValidID(m.SchoolID);
            m.FacilityName=Required(m.FacilityName,150,"Facility name");m.ConditionDescription=Required(m.ConditionDescription,1000,"Condition description");
            Choice(m.ConditionStatus,Conditions,"condition");m.Remarks=Optional(m.Remarks,500,"Remarks");
            return dal.InsertAssessment(actor,m);
        }
        private static void ValidateRequirement(InfrastructureRequirementModel m)
        {
            if(m==null)throw new RequirementValidationException("Complete the requirement form.");ValidID(m.SchoolID);ValidID(m.CategoryID);
            m.Title=Required(m.Title,200,"Title");m.Description=Required(m.Description,10000,"Description");
            Choice(m.Severity,Severities,"severity");Choice(m.Urgency,Urgencies,"urgency");
            if(m.BeneficiaryCount<=0)throw new RequirementValidationException("Beneficiary count must be a positive whole number.");
        }
        public int CreateDraft(int actor,InfrastructureRequirementModel m){Actor(actor);ValidateRequirement(m);return dal.CreateDraft(actor,m);}
        public bool UpdateDraft(int actor,InfrastructureRequirementModel m)
        {Actor(actor);ValidateRequirement(m);ValidID(m.RequirementID);ValidVersion(m.RowVersion);return dal.UpdateDraft(actor,m);}
        public bool SubmitDraft(int actor,int id,byte[] version){Actor(actor);ValidID(id);ValidVersion(version);return dal.SubmitDraft(actor,id,version);}
        public List<InfrastructureRequirementModel> GetRequirements(int actor,int schoolId){Actor(actor);ValidID(schoolId);return dal.GetRequirements(actor,schoolId);}
        public InfrastructureRequirementModel GetRequirement(int actor,int id){Actor(actor);ValidID(id);return dal.GetRequirement(actor,id);}
        public List<RequirementHistoryModel> GetHistory(int actor,int id){Actor(actor);ValidID(id);return dal.GetHistory(actor,id);}
        public List<RequirementEvidenceModel> GetEvidence(int actor,int id){Actor(actor);ValidID(id);return dal.GetEvidenceList(actor,id);}
        private static bool Begins(byte[] data,params byte[] sig)
        {return data.Length>=sig.Length && sig.SequenceEqual(data.Take(sig.Length));}
        private static string MimeFor(string extension,byte[] data)
        {
            if(extension==".jpg"||extension==".jpeg") {if(Begins(data,255,216,255))return "image/jpeg";}
            if(extension==".png"&&Begins(data,137,80,78,71,13,10,26,10))return "image/png";
            if(extension==".pdf"&&Begins(data,37,80,68,70,45))return "application/pdf";
            throw new RequirementValidationException("Select a valid JPEG, PNG or PDF file.");
        }
        public int UploadEvidence(int actor,int requirementId,HttpPostedFile upload,string description,string root)
        {
            Actor(actor);ValidID(requirementId);
            var requirement=dal.GetRequirement(actor,requirementId);
            if(requirement==null||requirement.RequirementStatus!="Draft"||!dal.CanAccessSchool(actor,requirement.SchoolID,true))
                throw new RequirementValidationException("Evidence can only be added to an authorized draft.");
            description=Optional(description,500,"Evidence description");
            if(upload==null||upload.ContentLength<=0||upload.ContentLength>MaxEvidenceBytes)
                throw new RequirementValidationException("Choose a file up to 2 MB.");
            string original=Path.GetFileName(upload.FileName??"");
            string ext=Path.GetExtension(original).ToLowerInvariant();
            if(!new[]{".jpg",".jpeg",".png",".pdf"}.Contains(ext))throw new RequirementValidationException("Only JPEG, PNG and PDF files are allowed.");
            byte[] data;
            using(var buffer=new MemoryStream())
            {
                byte[] chunk=new byte[8192];int read;
                while((read=upload.InputStream.Read(chunk,0,chunk.Length))>0)
                { if(buffer.Length+read>MaxEvidenceBytes)throw new RequirementValidationException("File exceeds 2 MB.");buffer.Write(chunk,0,read); }
                data=buffer.ToArray();
            }
            if(data.Length==0||data.Length!=upload.ContentLength)throw new RequirementValidationException("File upload was incomplete.");
            string mime=MimeFor(ext,data);
            if(!string.Equals(upload.ContentType,mime,StringComparison.OrdinalIgnoreCase)&&
               !string.Equals(upload.ContentType,"application/octet-stream",StringComparison.OrdinalIgnoreCase))
                throw new RequirementValidationException("File type does not match the selected file.");
            // Store a generated key, not the client's name/path. Serve only as an attachment.
            string key=Guid.NewGuid().ToString("N")+(ext==".jpeg"?".jpg":ext);
            string safeName="Evidence-"+key;
            Directory.CreateDirectory(root);
            string physical=Path.Combine(root,key);
            bool stored=false;bool databaseStarted=false;
            try
            {
                using(var stream=new FileStream(physical,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {stored=true;stream.Write(data,0,data.Length);}
                databaseStarted=true;
                int id=dal.AddEvidence(actor,new RequirementEvidenceModel{
                    RequirementID=requirementId,FileName=safeName,FilePath=key,FileType=mime,
                    FileSizeBytes=data.LongLength,Description=description});
                if(id==0){File.Delete(physical);return 0;}return id;
            }
            catch
            {
                // Preserve generated file if DB outcome is uncertain: avoid deleting a committed record's evidence.
                // Clean incomplete file before DB work; do not expose physical paths.
                if(stored&&!databaseStarted)
                {try{File.Delete(physical);}catch(IOException){System.Diagnostics.Trace.TraceWarning("Evidence cleanup failed.");}catch(UnauthorizedAccessException){System.Diagnostics.Trace.TraceWarning("Evidence cleanup denied.");}}
                else if(stored)System.Diagnostics.Trace.TraceWarning("Evidence upload requires reconciliation.");
                throw;
            }
        }
        public string GetAuthorizedEvidencePath(int actor,int evidenceId,string root,out RequirementEvidenceModel evidence)
        {
            Actor(actor);ValidID(evidenceId);
            evidence=dal.GetEvidence(actor,evidenceId);
            if(evidence==null||!Regex.IsMatch(evidence.FilePath??"",@"\A[0-9a-f]{32}\.(jpg|png|pdf)\z",RegexOptions.CultureInvariant))
                return null;
            string physical=Path.Combine(root,evidence.FilePath);
            if(!File.Exists(physical)||new FileInfo(physical).Length!=evidence.FileSizeBytes)return null;
            return physical;
        }
    }
}
