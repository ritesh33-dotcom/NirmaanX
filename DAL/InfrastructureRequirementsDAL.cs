using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.DAL
{
    public sealed class InfrastructureRequirementsDAL
    {
        // Approved module policy: active approved-school members may read;
        // active primary School Representatives may write.
        private static string Access(string schoolId, bool write)
        {
            // Keep the inner school alias distinct from the outer school alias (s).
            return @"EXISTS (SELECT 1 FROM dbo.Schools authSchool
                INNER JOIN dbo.SchoolMembers sm ON sm.SchoolID=authSchool.SchoolID
                INNER JOIN dbo.Users u ON u.UserID=sm.UserID
                INNER JOIN dbo.UserRoles ur ON ur.UserID=u.UserID
                INNER JOIN dbo.Roles ro ON ro.RoleID=ur.RoleID
                WHERE authSchool.SchoolID=" + schoolId + @" AND authSchool.VerificationStatus=N'Approved'
                AND sm.UserID=@UserID AND sm.IsActive=1 AND u.IsActive=1
                AND ro.IsActive=1 AND ro.RoleName=N'School Representative'"
                + (write ? " AND sm.IsPrimary=1" : "") + ")";
        }
        private static SqlCommand Cmd(SqlConnection con, string sql, int actor, SqlTransaction tx = null)
        {
            var cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = actor;
            return cmd;
        }
        private static void Int(SqlCommand c, string key, int value) { c.Parameters.Add(key, SqlDbType.Int).Value = value; }
        private static void Str(SqlCommand c, string key, int length, string value)
        {
            c.Parameters.Add(key, SqlDbType.NVarChar, length).Value = (object)value ?? DBNull.Value;
        }
        private static string NullableString(SqlDataReader r, string name)
        { return r[name] == DBNull.Value ? null : (string)r[name]; }
        private static DateTime? NullableDate(SqlDataReader r, string name)
        { return r[name] == DBNull.Value ? (DateTime?)null : (DateTime)r[name]; }
        public List<RequirementSchoolOption> GetSchools(int actor)
        {
            var list = new List<RequirementSchoolOption>();
            using (var con = DatabaseHelper.GetConnection())
            using (var c = Cmd(con, "SELECT s.SchoolID,s.SchoolName,CAST(CASE WHEN " + Access("s.SchoolID",true) +
                " THEN 1 ELSE 0 END AS BIT) AS CanWrite FROM dbo.Schools s WHERE " + Access("s.SchoolID",false) + " ORDER BY s.SchoolName;",actor))
            {
                con.Open();
                using (var r = c.ExecuteReader()) while (r.Read()) list.Add(new RequirementSchoolOption {
                    SchoolID=(int)r["SchoolID"], SchoolName=(string)r["SchoolName"], CanWrite=(bool)r["CanWrite"] });
            }
            return list;
        }
        public bool CanAccessSchool(int actor, int schoolId, bool write)
        {
            using (var con=DatabaseHelper.GetConnection())
            using (var c=Cmd(con,"SELECT CASE WHEN " + Access("@SchoolID",write) + " THEN 1 ELSE 0 END;",actor))
            { Int(c,"@SchoolID",schoolId); con.Open(); return (int)c.ExecuteScalar()==1; }
        }
        public List<RequirementCategoryModel> GetCategories(int actor)
        {
            var list=new List<RequirementCategoryModel>();
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"SELECT CategoryID,CategoryName,IsActive FROM dbo.RequirementCategories
                WHERE IsActive=1 AND EXISTS(SELECT 1 FROM dbo.Schools s WHERE " + Access("s.SchoolID",false) + ") ORDER BY CategoryName;",actor))
            { con.Open(); using(var r=c.ExecuteReader()) while(r.Read()) list.Add(new RequirementCategoryModel{
                CategoryID=(int)r["CategoryID"], CategoryName=(string)r["CategoryName"],IsActive=(bool)r["IsActive"]}); }
            return list;
        }
        public int InsertAssessment(int actor, FacilityAssessmentModel m)
        {
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"INSERT dbo.FacilityAssessments(SchoolID,FacilityName,ConditionDescription,ConditionStatus,AssessedBy,Remarks)
                OUTPUT INSERTED.AssessmentID SELECT @SchoolID,@FacilityName,@Description,@Status,@UserID,@Remarks
                WHERE " + Access("@SchoolID",true) + ";",actor))
            {
                Int(c,"@SchoolID",m.SchoolID); Str(c,"@FacilityName",150,m.FacilityName); Str(c,"@Description",1000,m.ConditionDescription);
                Str(c,"@Status",30,m.ConditionStatus); Str(c,"@Remarks",500,m.Remarks);
                con.Open(); object id=c.ExecuteScalar(); return id==null ? 0 : (int)id;
            }
        }
        public List<FacilityAssessmentModel> GetAssessments(int actor,int schoolId)
        {
            var list=new List<FacilityAssessmentModel>();
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"SELECT AssessmentID,SchoolID,FacilityName,ConditionDescription,ConditionStatus,AssessedBy,AssessmentDate,Remarks
                FROM dbo.FacilityAssessments a WHERE a.SchoolID=@SchoolID AND "+Access("a.SchoolID",false)+" ORDER BY a.AssessmentDate DESC,a.AssessmentID DESC;",actor))
            {
                Int(c,"@SchoolID",schoolId); con.Open(); using(var r=c.ExecuteReader()) while(r.Read()) list.Add(new FacilityAssessmentModel {
                    AssessmentID=(int)r["AssessmentID"],SchoolID=(int)r["SchoolID"],FacilityName=(string)r["FacilityName"],
                    ConditionDescription=(string)r["ConditionDescription"],ConditionStatus=(string)r["ConditionStatus"],
                    AssessedBy=(int)r["AssessedBy"],AssessmentDate=(DateTime)r["AssessmentDate"],Remarks=NullableString(r,"Remarks")});
            }
            return list;
        }
        private const string RequirementSelect=@"SELECT r.RequirementID,r.SchoolID,r.CategoryID,r.SubmittedBy,r.Title,r.Description,
            r.Severity,r.Urgency,r.BeneficiaryCount,r.RequirementStatus,r.SubmittedAt,r.CreatedAt,r.UpdatedAt,r.RowVersion,
            s.SchoolName,c.CategoryName FROM dbo.Requirements r INNER JOIN dbo.Schools s ON s.SchoolID=r.SchoolID
            INNER JOIN dbo.RequirementCategories c ON c.CategoryID=r.CategoryID ";
        private static InfrastructureRequirementModel MapRequirement(SqlDataReader r)
        {
            return new InfrastructureRequirementModel {
                RequirementID=(int)r["RequirementID"],SchoolID=(int)r["SchoolID"],CategoryID=(int)r["CategoryID"],SubmittedBy=(int)r["SubmittedBy"],
                Title=(string)r["Title"],Description=(string)r["Description"],Severity=(string)r["Severity"],Urgency=(string)r["Urgency"],
                BeneficiaryCount=(int)r["BeneficiaryCount"],RequirementStatus=(string)r["RequirementStatus"],SubmittedAt=NullableDate(r,"SubmittedAt"),
                CreatedAt=(DateTime)r["CreatedAt"],UpdatedAt=NullableDate(r,"UpdatedAt"),RowVersion=(byte[])r["RowVersion"],
                SchoolName=(string)r["SchoolName"],CategoryName=(string)r["CategoryName"] };
        }
        public List<InfrastructureRequirementModel> GetRequirements(int actor,int schoolId)
        {
            var list=new List<InfrastructureRequirementModel>();
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,RequirementSelect+" WHERE r.SchoolID=@SchoolID AND "+Access("r.SchoolID",false)
                +" ORDER BY r.CreatedAt DESC,r.RequirementID DESC;",actor))
            { Int(c,"@SchoolID",schoolId); con.Open();using(var r=c.ExecuteReader())while(r.Read())list.Add(MapRequirement(r)); }
            return list;
        }
        public InfrastructureRequirementModel GetRequirement(int actor,int id)
        {
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,RequirementSelect+" WHERE r.RequirementID=@ID AND "+Access("r.SchoolID",false)+";",actor))
            { Int(c,"@ID",id);con.Open();using(var r=c.ExecuteReader())return r.Read()?MapRequirement(r):null; }
        }
        private static void RequirementParams(SqlCommand c,InfrastructureRequirementModel m)
        {
            Int(c,"@SchoolID",m.SchoolID);Int(c,"@CategoryID",m.CategoryID);Str(c,"@Title",200,m.Title);
            Str(c,"@Description",-1,m.Description);Str(c,"@Severity",20,m.Severity);Str(c,"@Urgency",20,m.Urgency);Int(c,"@BeneficiaryCount",m.BeneficiaryCount);
        }
        public int CreateDraft(int actor,InfrastructureRequirementModel m)
        {
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"INSERT dbo.Requirements(SchoolID,CategoryID,SubmittedBy,Title,Description,Severity,Urgency,BeneficiaryCount,RequirementStatus)
                OUTPUT INSERTED.RequirementID SELECT @SchoolID,@CategoryID,@UserID,@Title,@Description,@Severity,@Urgency,@BeneficiaryCount,N'Draft'
                WHERE "+Access("@SchoolID",true)+" AND EXISTS(SELECT 1 FROM dbo.RequirementCategories WHERE CategoryID=@CategoryID AND IsActive=1);",actor))
            { RequirementParams(c,m);con.Open();object id=c.ExecuteScalar();return id==null?0:(int)id; }
        }
        private static void Version(SqlCommand c,byte[] version)
        { c.Parameters.Add("@RowVersion",SqlDbType.Binary,8).Value=version; }
        public bool UpdateDraft(int actor,InfrastructureRequirementModel m)
        {
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"UPDATE r SET CategoryID=@CategoryID,Title=@Title,Description=@Description,Severity=@Severity,Urgency=@Urgency,
                BeneficiaryCount=@BeneficiaryCount,UpdatedAt=SYSUTCDATETIME()
                FROM dbo.Requirements r WHERE r.RequirementID=@ID AND r.SchoolID=@SchoolID AND r.RequirementStatus=N'Draft'
                AND r.RowVersion=@RowVersion AND "+Access("r.SchoolID",true)+
                " AND EXISTS(SELECT 1 FROM dbo.RequirementCategories WHERE CategoryID=@CategoryID AND IsActive=1);",actor))
            { RequirementParams(c,m);Int(c,"@ID",m.RequirementID);Version(c,m.RowVersion);con.Open();return c.ExecuteNonQuery()==1; }
        }
        public bool SubmitDraft(int actor,int id,byte[] version)
        {
            using(var con=DatabaseHelper.GetConnection())
            {
                con.Open();using(var tx=con.BeginTransaction(IsolationLevel.Serializable))
                {
                    using(var c=Cmd(con,@"UPDATE r SET RequirementStatus=N'Submitted',SubmittedAt=SYSUTCDATETIME(),UpdatedAt=SYSUTCDATETIME()
                        FROM dbo.Requirements r WHERE r.RequirementID=@ID AND r.RequirementStatus=N'Draft' AND r.RowVersion=@RowVersion
                        AND "+Access("r.SchoolID",true)+" AND EXISTS(SELECT 1 FROM dbo.RequirementCategories c WHERE c.CategoryID=r.CategoryID AND c.IsActive=1);",actor,tx))
                    { Int(c,"@ID",id);Version(c,version);if(c.ExecuteNonQuery()!=1){tx.Rollback();return false;} }
                    using(var c=Cmd(con,@"INSERT dbo.RequirementStatusHistory(RequirementID,OldStatus,NewStatus,ChangedBy)
                        VALUES(@ID,N'Draft',N'Submitted',@UserID);",actor,tx))
                    { Int(c,"@ID",id);if(c.ExecuteNonQuery()!=1)throw new InvalidOperationException("History not saved."); }
                    tx.Commit();return true;
                }
            }
        }
        public List<RequirementHistoryModel> GetHistory(int actor,int id)
        {
            var list=new List<RequirementHistoryModel>();
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,@"SELECT h.HistoryID,h.OldStatus,h.NewStatus,h.ChangedBy,h.Remarks,h.ChangedAt
                FROM dbo.RequirementStatusHistory h INNER JOIN dbo.Requirements r ON r.RequirementID=h.RequirementID
                WHERE h.RequirementID=@ID AND "+Access("r.SchoolID",false)+" ORDER BY h.ChangedAt DESC,h.HistoryID DESC;",actor))
            {Int(c,"@ID",id);con.Open();using(var r=c.ExecuteReader())while(r.Read())list.Add(new RequirementHistoryModel{
                HistoryID=(int)r["HistoryID"],OldStatus=(string)r["OldStatus"],NewStatus=(string)r["NewStatus"],ChangedBy=(int)r["ChangedBy"],Remarks=NullableString(r,"Remarks"),ChangedAt=(DateTime)r["ChangedAt"]});}
            return list;
        }
        public int AddEvidence(int actor,RequirementEvidenceModel m)
        {
            using(var con=DatabaseHelper.GetConnection())
            {
                con.Open();
                using(var tx=con.BeginTransaction(IsolationLevel.Serializable))
                {
                    using(var c=Cmd(con,@"INSERT dbo.RequirementEvidence(RequirementID,FileName,FilePath,FileType,FileSizeBytes,UploadedBy,Description)
                        OUTPUT INSERTED.EvidenceID SELECT r.RequirementID,@FileName,@FilePath,@FileType,@Size,@UserID,@Description
                        FROM dbo.Requirements r WITH(UPDLOCK,HOLDLOCK) WHERE r.RequirementID=@ID AND r.RequirementStatus=N'Draft' AND "+Access("r.SchoolID",true)+";",actor,tx))
                    {
                        Int(c,"@ID",m.RequirementID);Str(c,"@FileName",255,m.FileName);Str(c,"@FilePath",500,m.FilePath);
                        Str(c,"@FileType",100,m.FileType);c.Parameters.Add("@Size",SqlDbType.BigInt).Value=m.FileSizeBytes;Str(c,"@Description",500,m.Description);
                        object id=c.ExecuteScalar();if(id==null){tx.Rollback();return 0;}tx.Commit();return (int)id;
                    }
                }
            }
        }
        private static RequirementEvidenceModel MapEvidence(SqlDataReader r)
        {
            return new RequirementEvidenceModel{EvidenceID=(int)r["EvidenceID"],RequirementID=(int)r["RequirementID"],
                FileName=(string)r["FileName"],FilePath=(string)r["FilePath"],FileType=(string)r["FileType"],FileSizeBytes=(long)r["FileSizeBytes"],
                UploadedBy=(int)r["UploadedBy"],UploadedAt=(DateTime)r["UploadedAt"],Description=NullableString(r,"Description")};
        }
        private const string EvidenceSelect=@"SELECT e.EvidenceID,e.RequirementID,e.FileName,e.FilePath,e.FileType,e.FileSizeBytes,e.UploadedBy,e.UploadedAt,e.Description
            FROM dbo.RequirementEvidence e INNER JOIN dbo.Requirements r ON r.RequirementID=e.RequirementID WHERE e.IsActive=1 AND ";
        public List<RequirementEvidenceModel> GetEvidenceList(int actor,int requirementId)
        {
            var list=new List<RequirementEvidenceModel>();
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,EvidenceSelect+" e.RequirementID=@ID AND "+Access("r.SchoolID",false)+" ORDER BY e.UploadedAt DESC,e.EvidenceID DESC;",actor))
            {Int(c,"@ID",requirementId);con.Open();using(var r=c.ExecuteReader())while(r.Read())list.Add(MapEvidence(r));}
            return list;
        }
        public RequirementEvidenceModel GetEvidence(int actor,int evidenceId)
        {
            using(var con=DatabaseHelper.GetConnection())
            using(var c=Cmd(con,EvidenceSelect+" e.EvidenceID=@ID AND "+Access("r.SchoolID",false)+";",actor))
            {Int(c,"@ID",evidenceId);con.Open();using(var r=c.ExecuteReader())return r.Read()?MapEvidence(r):null;}
        }
    }
}
