using System;
using System.Data;
using System.Data.SqlClient;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.DAL
{
    public class SchoolDAL
    {
        public int RegisterSchool(
            SchoolModel school,
            int userId,
            string designation)
        {
            if (school == null)
                throw new ArgumentNullException(nameof(school));

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(IsolationLevel.Serializable))
                {
                    // Verify active school representative
                    const string roleQuery = @"
                        SELECT CASE WHEN EXISTS
                        (
                            SELECT 1
                            FROM dbo.Users u
                            INNER JOIN dbo.UserRoles ur
                                ON u.UserID = ur.UserID
                            INNER JOIN dbo.Roles r
                                ON ur.RoleID = r.RoleID
                            WHERE u.UserID = @UserID
                                AND u.IsActive = 1
                                AND r.IsActive = 1
                                AND r.RoleName = @RoleName
                        )
                        THEN 1 ELSE 0 END;";

                    using (SqlCommand cmd =
                        new SqlCommand(roleQuery, con, transaction))
                    {
                        cmd.Parameters.Add(
                            "@UserID", SqlDbType.Int).Value = userId;

                        cmd.Parameters.Add(
                            "@RoleName", SqlDbType.NVarChar, 50
                        ).Value = "School Representative";

                        bool authorized =
                            Convert.ToInt32(cmd.ExecuteScalar()) == 1;

                        if (!authorized)
                            throw new UnauthorizedAccessException(
                                "School registration access denied.");
                    }

                    int schoolId;

                    // Insert school
                    const string schoolQuery = @"
                        INSERT INTO dbo.Schools
                        (
                            UDISECode,
                            SchoolName,
                            SchoolType,
                            Address,
                            VillageOrCity,
                            Taluka,
                            District,
                            State,
                            Pincode,
                            ContactNumber
                        )
                        OUTPUT INSERTED.SchoolID
                        VALUES
                        (
                            @UDISECode,
                            @SchoolName,
                            @SchoolType,
                            @Address,
                            @VillageOrCity,
                            @Taluka,
                            @District,
                            @State,
                            @Pincode,
                            @ContactNumber
                        );";

                    using (SqlCommand cmd =
                        new SqlCommand(schoolQuery, con, transaction))
                    {
                        cmd.Parameters.Add("@UDISECode",
                            SqlDbType.VarChar, 11).Value =
                            school.UDISECode;

                        cmd.Parameters.Add("@SchoolName",
                            SqlDbType.NVarChar, 200).Value =
                            school.SchoolName;

                        cmd.Parameters.Add("@SchoolType",
                            SqlDbType.NVarChar, 60).Value =
                            school.SchoolType;

                        cmd.Parameters.Add("@Address",
                            SqlDbType.NVarChar, 300).Value =
                            school.Address;

                        cmd.Parameters.Add("@VillageOrCity",
                            SqlDbType.NVarChar, 100).Value =
                            GetDbValue(school.VillageOrCity);

                        cmd.Parameters.Add("@Taluka",
                            SqlDbType.NVarChar, 100).Value =
                            school.Taluka;

                        cmd.Parameters.Add("@District",
                            SqlDbType.NVarChar, 100).Value =
                            school.District;

                        cmd.Parameters.Add("@State",
                            SqlDbType.NVarChar, 100).Value =
                            school.State;

                        cmd.Parameters.Add("@Pincode",
                            SqlDbType.VarChar, 6).Value =
                            GetDbValue(school.Pincode);

                        cmd.Parameters.Add("@ContactNumber",
                            SqlDbType.NVarChar, 15).Value =
                            GetDbValue(school.ContactNumber);

                        schoolId =
                            Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Register the primary school member
                    const string memberQuery = @"
                        INSERT INTO dbo.SchoolMembers
                        (
                            SchoolID,
                            UserID,
                            Designation,
                            IsPrimary,
                            IsActive
                        )
                        VALUES
                        (
                            @SchoolID,
                            @UserID,
                            @Designation,
                            1,
                            1
                        );";

                    using (SqlCommand cmd =
                        new SqlCommand(memberQuery, con, transaction))
                    {
                        cmd.Parameters.Add(
                            "@SchoolID", SqlDbType.Int
                        ).Value = schoolId;

                        cmd.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = userId;

                        cmd.Parameters.Add(
                            "@Designation", SqlDbType.NVarChar, 100
                        ).Value = GetDbValue(designation);

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException(
                                "Unable to create school membership.");
                    }

                    transaction.Commit();

                    return schoolId;
                }
            }
        }
        // Update an authorized primary member's pending school
        public bool UpdateSchoolProfile(
            SchoolModel school,
            int userId)
        {
            return SaveSchoolProfile(school, userId, null);
        }

        public bool ResubmitSchoolProfile(SchoolModel school, int userId, int requestId)
        {
            if (requestId <= 0) return false;
            return SaveSchoolProfile(school, userId, requestId);
        }

        private bool SaveSchoolProfile(SchoolModel school, int userId, int? requestId)
        {
            if (school == null)
                throw new ArgumentNullException(nameof(school));

            if (school.SchoolID <= 0)
                throw new ArgumentException("Invalid school ID.");

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            // Verify original concurrency token
            if (school.RowVersion == null ||
                school.RowVersion.Length != 8)
            {
                throw new ArgumentException(
                    "Invalid school row version.");
            }

            // Prevent missing required values and silent truncation
            if (string.IsNullOrWhiteSpace(school.SchoolName) ||
                school.SchoolName.Length > 200 ||
                string.IsNullOrWhiteSpace(school.SchoolType) ||
                school.SchoolType.Length > 60 ||
                string.IsNullOrWhiteSpace(school.Address) ||
                school.Address.Length > 300 ||
                string.IsNullOrWhiteSpace(school.Taluka) ||
                school.Taluka.Length > 100 ||
                string.IsNullOrWhiteSpace(school.District) ||
                school.District.Length > 100 ||
                string.IsNullOrWhiteSpace(school.State) ||
                school.State.Length > 100)
            {
                throw new ArgumentException(
                    "Invalid school information.");
            }

            if ((school.VillageOrCity != null &&
                 school.VillageOrCity.Length > 100) ||
                (school.Pincode != null &&
                 school.Pincode.Length > 6) ||
                (school.ContactNumber != null &&
                 school.ContactNumber.Length > 15))
            {
                throw new ArgumentException(
                    "Invalid optional school information.");
            }

            const string query = @"
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        DECLARE @now datetime2(7) = SYSUTCDATETIME();
        DECLARE @changed TABLE (SchoolID int);
        UPDATE s
        SET
            SchoolName = @SchoolName,
            SchoolType = @SchoolType,
            Address = @Address,
            VillageOrCity = @VillageOrCity,
            Taluka = @Taluka,
            District = @District,
            State = @State,
            Pincode = @Pincode,
            ContactNumber = @ContactNumber,
            UpdatedAt = @now,
            VerificationStatus = N'Pending'

        OUTPUT INSERTED.SchoolID INTO @changed (SchoolID)

        FROM dbo.Schools AS s

        WHERE s.SchoolID = @SchoolID

          AND s.RowVersion = @RowVersion

          AND (
              (@RequestID IS NULL AND s.VerificationStatus = N'Pending')
              OR
              (@RequestID IS NOT NULL AND s.VerificationStatus = N'ChangesRequested'
               AND EXISTS (
                   SELECT 1 FROM dbo.SchoolApprovalHistory AS h
                   WHERE h.SchoolID = s.SchoolID AND h.ApprovalHistoryID = @RequestID
                     AND h.NewStatus = N'ChangesRequested'
                     AND h.ApprovalHistoryID = (
                         SELECT TOP (1) recent.ApprovalHistoryID FROM dbo.SchoolApprovalHistory AS recent
                         WHERE recent.SchoolID = s.SchoolID
                         ORDER BY recent.ReviewedAt DESC, recent.ApprovalHistoryID DESC
                     )
               ))
          )

          AND EXISTS
          (
              SELECT 1

              FROM dbo.SchoolMembers AS sm

              INNER JOIN dbo.Users AS u
                  ON sm.UserID = u.UserID

              INNER JOIN dbo.UserRoles AS ur
                  ON u.UserID = ur.UserID

              INNER JOIN dbo.Roles AS r
                  ON ur.RoleID = r.RoleID

              WHERE sm.SchoolID = s.SchoolID

                AND sm.UserID = @UserID

                AND sm.IsPrimary = 1

                AND sm.IsActive = 1

                AND u.IsActive = 1

                AND r.IsActive = 1

                AND r.RoleName = @RoleName
          );
        IF (SELECT COUNT(*) FROM @changed) <> 1 RETURN;

        IF @RequestID IS NOT NULL
        BEGIN
            INSERT INTO dbo.SchoolResubmissions
                (SchoolID, ApprovalHistoryID, SubmittedBy, SubmittedAt, OldStatus, NewStatus)
            VALUES (@SchoolID, @RequestID, @UserID, @now, N'ChangesRequested', N'Pending');
            IF @@ROWCOUNT <> 1 RETURN;
        END;

        SELECT @SavedVersion = s.RowVersion FROM dbo.Schools AS s
        WHERE s.SchoolID = @SchoolID AND s.VerificationStatus = N'Pending';";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    // School ID
                    cmd.Parameters.Add(
                        "@SchoolID",
                        SqlDbType.Int
                    ).Value = school.SchoolID;

                    // Authenticated user ID
                    cmd.Parameters.Add(
                        "@UserID",
                        SqlDbType.Int
                    ).Value = userId;

                    // Required role
                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    // School name
                    cmd.Parameters.Add(
                        "@SchoolName",
                        SqlDbType.NVarChar,
                        200
                    ).Value = school.SchoolName.Trim();

                    // School type
                    cmd.Parameters.Add(
                        "@SchoolType",
                        SqlDbType.NVarChar,
                        60
                    ).Value = school.SchoolType.Trim();

                    // School address
                    cmd.Parameters.Add(
                        "@Address",
                        SqlDbType.NVarChar,
                        300
                    ).Value = school.Address.Trim();

                    // Village or city
                    cmd.Parameters.Add(
                        "@VillageOrCity",
                        SqlDbType.NVarChar,
                        100
                    ).Value = GetDbValue(
                        school.VillageOrCity);

                    // Taluka
                    cmd.Parameters.Add(
                        "@Taluka",
                        SqlDbType.NVarChar,
                        100
                    ).Value = school.Taluka.Trim();

                    // District
                    cmd.Parameters.Add(
                        "@District",
                        SqlDbType.NVarChar,
                        100
                    ).Value = school.District.Trim();

                    // State
                    cmd.Parameters.Add(
                        "@State",
                        SqlDbType.NVarChar,
                        100
                    ).Value = school.State.Trim();

                    // Pincode
                    cmd.Parameters.Add(
                        "@Pincode",
                        SqlDbType.VarChar,
                        6
                    ).Value = GetDbValue(
                        school.Pincode);

                    // Contact number
                    cmd.Parameters.Add(
                        "@ContactNumber",
                        SqlDbType.NVarChar,
                        15
                    ).Value = GetDbValue(
                        school.ContactNumber);

                    // Original row version
                    cmd.Parameters.Add(
                        "@RowVersion",
                        SqlDbType.Binary,
                        8
                    ).Value = school.RowVersion;

                    cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value =
                        requestId.HasValue ? (object)requestId.Value : DBNull.Value;
                    SqlParameter token = cmd.Parameters.Add("@SavedVersion", SqlDbType.Binary, 8);
                    token.Direction = ParameterDirection.Output;
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        cmd.Transaction = tx;
                        cmd.ExecuteNonQuery();
                        byte[] version = token.Value as byte[];
                        if (version == null || version.Length != 8)
                        {
                            tx.Rollback();
                            return false;
                        }
                        tx.Commit();
                        school.RowVersion = version;
                        return true;
                    }
                }
            }
        }
        // Retrieve school members for an authorized representative
        public DataTable GetSchoolMembers(
            int schoolId,
            int userId)
        {
            if (schoolId <= 0)
                throw new ArgumentException("Invalid school ID.");

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            DataTable members = new DataTable();

            const string query = @"
        SELECT
            sm.SchoolMemberID,
            sm.SchoolID,
            sm.UserID,
            s.SchoolName,
            u.FullName,
            sm.Designation,
            sm.IsPrimary,
            sm.IsActive,
            sm.JoinedAt

        FROM dbo.SchoolMembers AS sm

        INNER JOIN dbo.Users AS u
            ON sm.UserID = u.UserID

        INNER JOIN dbo.Schools AS s
            ON sm.SchoolID = s.SchoolID

        WHERE sm.SchoolID = @SchoolID

          AND EXISTS
          (
              SELECT 1

              FROM dbo.SchoolMembers AS currentMember

              INNER JOIN dbo.Users AS currentUserAccount
                  ON currentMember.UserID =
                     currentUserAccount.UserID

              INNER JOIN dbo.UserRoles AS ur
                  ON currentUserAccount.UserID =
                     ur.UserID

              INNER JOIN dbo.Roles AS r
                  ON ur.RoleID = r.RoleID

              WHERE currentMember.SchoolID =
                    sm.SchoolID

                AND currentMember.UserID = @UserID

                AND currentMember.IsActive = 1

                AND currentUserAccount.IsActive = 1

                AND r.IsActive = 1

                AND r.RoleName = @RoleName
          )

        ORDER BY
            sm.IsActive DESC,
            sm.IsPrimary DESC,
            u.FullName ASC,
            sm.SchoolMemberID ASC;";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    // School ID
                    cmd.Parameters.Add(
                        "@SchoolID",
                        SqlDbType.Int
                    ).Value = schoolId;

                    // Authenticated user ID
                    cmd.Parameters.Add(
                        "@UserID",
                        SqlDbType.Int
                    ).Value = userId;

                    // Required role
                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        members.Load(reader);
                    }
                }
            }

            return members;
        }
        // Add an existing registered user as a school member
        public int AddSchoolMember(
            int schoolId,
            int currentUserId,
            string email,
            string designation)
        {
            // Validate school ID
            if (schoolId <= 0)
                throw new ArgumentException("Invalid school ID.");

            // Validate current user ID
            if (currentUserId <= 0)
                throw new ArgumentException("Invalid user ID.");

            // Validate email address
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "Email address is required.");

            email = email.Trim();

            if (email.Length > 150)
                throw new ArgumentException(
                    "Email address is too long.");

            // Validate designation
            if (!string.IsNullOrWhiteSpace(designation))
            {
                designation = designation.Trim();

                if (designation.Length > 100)
                    throw new ArgumentException(
                        "Designation cannot exceed 100 characters.");
            }

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    // Verify current user's permission
                    const string authorizationQuery = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1

                    FROM dbo.SchoolMembers AS sm

                    INNER JOIN dbo.Users AS u
                        ON sm.UserID = u.UserID

                    INNER JOIN dbo.UserRoles AS ur
                        ON u.UserID = ur.UserID

                    INNER JOIN dbo.Roles AS r
                        ON ur.RoleID = r.RoleID

                    WHERE sm.SchoolID = @SchoolID

                      AND sm.UserID = @CurrentUserID

                      AND sm.IsActive = 1

                      AND sm.IsPrimary = 1

                      AND u.IsActive = 1

                      AND r.IsActive = 1

                      AND r.RoleName = @RoleName
                )
                THEN 1 ELSE 0 END;";

                    using (SqlCommand cmd =
                        new SqlCommand(
                            authorizationQuery,
                            con,
                            transaction))
                    {
                        cmd.Parameters.Add(
                            "@SchoolID",
                            SqlDbType.Int
                        ).Value = schoolId;

                        cmd.Parameters.Add(
                            "@CurrentUserID",
                            SqlDbType.Int
                        ).Value = currentUserId;

                        cmd.Parameters.Add(
                            "@RoleName",
                            SqlDbType.NVarChar,
                            50
                        ).Value = "School Representative";

                        bool authorized =
                            Convert.ToInt32(
                                cmd.ExecuteScalar()) == 1;

                        if (!authorized)
                        {
                            throw new UnauthorizedAccessException(
                                "Only an active primary representative " +
                                "can add school members.");
                        }
                    }

                    // Find eligible registered user
                    const string userQuery = @"
                SELECT u.UserID

                FROM dbo.Users AS u

                WHERE u.Email = @Email

                  AND u.IsActive = 1

                  AND EXISTS
                  (
                      SELECT 1

                      FROM dbo.UserRoles AS ur

                      INNER JOIN dbo.Roles AS r
                          ON ur.RoleID = r.RoleID

                      WHERE ur.UserID = u.UserID

                        AND r.IsActive = 1

                        AND r.RoleName = @RoleName
                  );";

                    int newMemberUserId;

                    using (SqlCommand cmd =
                        new SqlCommand(
                            userQuery,
                            con,
                            transaction))
                    {
                        cmd.Parameters.Add(
                            "@Email",
                            SqlDbType.NVarChar,
                            150
                        ).Value = email;

                        cmd.Parameters.Add(
                            "@RoleName",
                            SqlDbType.NVarChar,
                            50
                        ).Value = "School Representative";

                        object result = cmd.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value)
                        {
                            transaction.Rollback();

                            return -1;
                        }

                        newMemberUserId =
                            Convert.ToInt32(result);
                    }

                    // Prevent adding yourself
                    if (newMemberUserId == currentUserId)
                    {
                        transaction.Rollback();

                        return -2;
                    }

                    // Check existing school membership
                    const string membershipQuery = @"
                SELECT IsActive

                FROM dbo.SchoolMembers
                    WITH (UPDLOCK, HOLDLOCK)

                WHERE SchoolID = @SchoolID

                  AND UserID = @UserID;";

                    using (SqlCommand cmd =
                        new SqlCommand(
                            membershipQuery,
                            con,
                            transaction))
                    {
                        cmd.Parameters.Add(
                            "@SchoolID",
                            SqlDbType.Int
                        ).Value = schoolId;

                        cmd.Parameters.Add(
                            "@UserID",
                            SqlDbType.Int
                        ).Value = newMemberUserId;

                        object existingMembership =
                            cmd.ExecuteScalar();

                        if (existingMembership != null &&
                            existingMembership != DBNull.Value)
                        {
                            bool isActive =
                                Convert.ToBoolean(
                                    existingMembership);

                            transaction.Rollback();

                            if (isActive)
                                return -3;

                            return -4;
                        }
                    }

                    // Insert new school member
                    const string insertQuery = @"
                INSERT INTO dbo.SchoolMembers
                (
                    SchoolID,
                    UserID,
                    Designation,
                    IsPrimary,
                    IsActive
                )

                OUTPUT INSERTED.SchoolMemberID

                VALUES
                (
                    @SchoolID,
                    @UserID,
                    @Designation,
                    0,
                    1
                );";

                    int schoolMemberId;

                    using (SqlCommand cmd =
                        new SqlCommand(
                            insertQuery,
                            con,
                            transaction))
                    {
                        cmd.Parameters.Add(
                            "@SchoolID",
                            SqlDbType.Int
                        ).Value = schoolId;

                        cmd.Parameters.Add(
                            "@UserID",
                            SqlDbType.Int
                        ).Value = newMemberUserId;

                        cmd.Parameters.Add(
                            "@Designation",
                            SqlDbType.NVarChar,
                            100
                        ).Value = GetDbValue(designation);

                        schoolMemberId =
                            Convert.ToInt32(
                                cmd.ExecuteScalar());

                        if (schoolMemberId <= 0)
                        {
                            throw new InvalidOperationException(
                                "Unable to create school membership.");
                        }
                    }

                    // Save transaction
                    transaction.Commit();

                    return schoolMemberId;
                }
            }
        }
        // Update designation of an existing school member
        public bool UpdateMemberDesignation(
            int schoolId,
            int schoolMemberId,
            int currentUserId,
            string designation)
        {
            // Validate school ID
            if (schoolId <= 0)
                throw new ArgumentException(
                    "Invalid school ID.");

            // Validate school member ID
            if (schoolMemberId <= 0)
                throw new ArgumentException(
                    "Invalid school member ID.");

            // Validate authenticated user ID
            if (currentUserId <= 0)
                throw new ArgumentException(
                    "Invalid user ID.");

            // Validate designation
            if (!string.IsNullOrWhiteSpace(designation))
            {
                designation = designation.Trim();

                if (designation.Length > 100)
                {
                    throw new ArgumentException(
                        "Designation cannot exceed 100 characters.");
                }
            }

            const string query = @"
        UPDATE targetMember

        SET Designation = @Designation

        OUTPUT INSERTED.SchoolMemberID

        FROM dbo.SchoolMembers AS targetMember

        WHERE targetMember.SchoolID = @SchoolID

          AND targetMember.SchoolMemberID = @SchoolMemberID

          AND targetMember.IsActive = 1

          AND EXISTS
          (
              SELECT 1

              FROM dbo.SchoolMembers AS currentMember

              INNER JOIN dbo.Users AS u
                  ON currentMember.UserID = u.UserID

              INNER JOIN dbo.UserRoles AS ur
                  ON u.UserID = ur.UserID

              INNER JOIN dbo.Roles AS r
                  ON ur.RoleID = r.RoleID

              WHERE currentMember.SchoolID =
                    targetMember.SchoolID

                AND currentMember.UserID = @CurrentUserID

                AND currentMember.IsActive = 1

                AND currentMember.IsPrimary = 1

                AND u.IsActive = 1

                AND r.IsActive = 1

                AND r.RoleName = @RoleName
          );";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    // School ID
                    cmd.Parameters.Add(
                        "@SchoolID",
                        SqlDbType.Int
                    ).Value = schoolId;

                    // Target school member ID
                    cmd.Parameters.Add(
                        "@SchoolMemberID",
                        SqlDbType.Int
                    ).Value = schoolMemberId;

                    // Authenticated user ID
                    cmd.Parameters.Add(
                        "@CurrentUserID",
                        SqlDbType.Int
                    ).Value = currentUserId;

                    // Required role
                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    // Updated designation
                    cmd.Parameters.Add(
                        "@Designation",
                        SqlDbType.NVarChar,
                        100
                    ).Value = GetDbValue(designation);

                    // Open database connection
                    con.Open();

                    // Execute update
                    object result = cmd.ExecuteScalar();

                    // Update failed or access denied
                    if (result == null ||
                        result == DBNull.Value)
                    {
                        return false;
                    }

                    // Confirm correct membership was updated
                    return Convert.ToInt32(result) ==
                           schoolMemberId;
                }
            }
        }
        // =====================================================
        // TRANSFER PRIMARY SCHOOL MEMBERSHIP
        // =====================================================

        public bool TransferPrimaryMembership(
            int schoolId,
            int newPrimarySchoolMemberId,
            int currentUserId)
        {
            // Validate school ID
            if (schoolId <= 0)
            {
                throw new ArgumentException(
                    "Invalid school ID.");
            }

            // Validate target membership ID
            if (newPrimarySchoolMemberId <= 0)
            {
                throw new ArgumentException(
                    "Invalid school member ID.");
            }

            // Validate authenticated user ID
            if (currentUserId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.");
            }

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    try
                    {
                        // =========================================
                        // STEP 1: VERIFY CURRENT PRIMARY MEMBER
                        // =========================================

                        const string currentPrimaryQuery = @"

                    SELECT sm.SchoolMemberID

                    FROM dbo.SchoolMembers AS sm
                        WITH (UPDLOCK, HOLDLOCK)

                    INNER JOIN dbo.Users AS u
                        ON sm.UserID = u.UserID

                    WHERE sm.SchoolID = @SchoolID

                      AND sm.UserID = @CurrentUserID

                      AND sm.IsPrimary = 1

                      AND sm.IsActive = 1

                      AND u.IsActive = 1

                      AND EXISTS
                      (
                          SELECT 1

                          FROM dbo.UserRoles AS ur

                          INNER JOIN dbo.Roles AS r
                              ON ur.RoleID = r.RoleID

                          WHERE ur.UserID = u.UserID

                            AND r.IsActive = 1

                            AND r.RoleName = @RoleName
                      );
                ";

                        int currentPrimaryMemberId;

                        using (SqlCommand cmd =
                            new SqlCommand(
                                currentPrimaryQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.Add(
                                "@SchoolID",
                                SqlDbType.Int
                            ).Value = schoolId;

                            cmd.Parameters.Add(
                                "@CurrentUserID",
                                SqlDbType.Int
                            ).Value = currentUserId;

                            cmd.Parameters.Add(
                                "@RoleName",
                                SqlDbType.NVarChar,
                                50
                            ).Value = "School Representative";

                            object result =
                                cmd.ExecuteScalar();

                            // Current user is not an eligible primary
                            if (result == null ||
                                result == DBNull.Value)
                            {
                                transaction.Rollback();

                                return false;
                            }

                            currentPrimaryMemberId =
                                Convert.ToInt32(result);
                        }


                        // =========================================
                        // STEP 2: PREVENT SELF TRANSFER
                        // =========================================

                        if (currentPrimaryMemberId ==
                            newPrimarySchoolMemberId)
                        {
                            transaction.Rollback();

                            return false;
                        }


                        // =========================================
                        // STEP 3: VERIFY NEW PRIMARY MEMBER
                        // =========================================

                        const string targetMemberQuery = @"

                    SELECT sm.SchoolMemberID

                    FROM dbo.SchoolMembers AS sm
                        WITH (UPDLOCK, HOLDLOCK)

                    INNER JOIN dbo.Users AS u
                        ON sm.UserID = u.UserID

                    WHERE sm.SchoolID = @SchoolID

                      AND sm.SchoolMemberID =
                          @NewPrimarySchoolMemberID

                      AND sm.UserID <> @CurrentUserID

                      AND sm.IsPrimary = 0

                      AND sm.IsActive = 1

                      AND u.IsActive = 1

                      AND EXISTS
                      (
                          SELECT 1

                          FROM dbo.UserRoles AS ur

                          INNER JOIN dbo.Roles AS r
                              ON ur.RoleID = r.RoleID

                          WHERE ur.UserID = u.UserID

                            AND r.IsActive = 1

                            AND r.RoleName = @RoleName
                      );
                ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                targetMemberQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.Add(
                                "@SchoolID",
                                SqlDbType.Int
                            ).Value = schoolId;

                            cmd.Parameters.Add(
                                "@NewPrimarySchoolMemberID",
                                SqlDbType.Int
                            ).Value = newPrimarySchoolMemberId;

                            cmd.Parameters.Add(
                                "@CurrentUserID",
                                SqlDbType.Int
                            ).Value = currentUserId;

                            cmd.Parameters.Add(
                                "@RoleName",
                                SqlDbType.NVarChar,
                                50
                            ).Value = "School Representative";

                            object result =
                                cmd.ExecuteScalar();

                            if (result == null ||
                                result == DBNull.Value ||
                                Convert.ToInt32(result) !=
                                    newPrimarySchoolMemberId)
                            {
                                transaction.Rollback();

                                return false;
                            }
                        }


                        // =========================================
                        // STEP 4: REMOVE CURRENT PRIMARY STATUS
                        // =========================================

                        const string removePrimaryQuery = @"

                    SET NOCOUNT ON;

                    DECLARE @Updated TABLE
                    (
                        SchoolMemberID INT NOT NULL
                    );

                    UPDATE dbo.SchoolMembers

                    SET IsPrimary = 0

                    OUTPUT INSERTED.SchoolMemberID
                    INTO @Updated (SchoolMemberID)

                    WHERE SchoolID = @SchoolID

                      AND SchoolMemberID =
                          @CurrentPrimaryMemberID

                      AND UserID = @CurrentUserID

                      AND IsPrimary = 1

                      AND IsActive = 1;

                    SELECT COUNT(*)
                    FROM @Updated;
                ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                removePrimaryQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.Add(
                                "@SchoolID",
                                SqlDbType.Int
                            ).Value = schoolId;

                            cmd.Parameters.Add(
                                "@CurrentPrimaryMemberID",
                                SqlDbType.Int
                            ).Value = currentPrimaryMemberId;

                            cmd.Parameters.Add(
                                "@CurrentUserID",
                                SqlDbType.Int
                            ).Value = currentUserId;

                            int affectedRows =
                                Convert.ToInt32(
                                    cmd.ExecuteScalar());

                            if (affectedRows != 1)
                            {
                                transaction.Rollback();

                                return false;
                            }
                        }


                        // =========================================
                        // STEP 5: ASSIGN NEW PRIMARY STATUS
                        // =========================================

                        const string assignPrimaryQuery = @"

                    SET NOCOUNT ON;

                    DECLARE @Updated TABLE
                    (
                        SchoolMemberID INT NOT NULL
                    );

                    UPDATE dbo.SchoolMembers

                    SET IsPrimary = 1

                    OUTPUT INSERTED.SchoolMemberID
                    INTO @Updated (SchoolMemberID)

                    WHERE SchoolID = @SchoolID

                      AND SchoolMemberID =
                          @NewPrimarySchoolMemberID

                      AND UserID <> @CurrentUserID

                      AND IsPrimary = 0

                      AND IsActive = 1;

                    SELECT COUNT(*)
                    FROM @Updated;
                ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                assignPrimaryQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.Add(
                                "@SchoolID",
                                SqlDbType.Int
                            ).Value = schoolId;

                            cmd.Parameters.Add(
                                "@NewPrimarySchoolMemberID",
                                SqlDbType.Int
                            ).Value = newPrimarySchoolMemberId;

                            cmd.Parameters.Add(
                                "@CurrentUserID",
                                SqlDbType.Int
                            ).Value = currentUserId;

                            int affectedRows =
                                Convert.ToInt32(
                                    cmd.ExecuteScalar());

                            if (affectedRows != 1)
                            {
                                transaction.Rollback();

                                return false;
                            }
                        }


                        // =========================================
                        // STEP 6: VERIFY FINAL PRIMARY MEMBERSHIP
                        // =========================================

                        const string verificationQuery = @"

                    SELECT CASE
                        WHEN COUNT(*) = 1
                         AND MAX(SchoolMemberID) =
                             @NewPrimarySchoolMemberID
                        THEN 1
                        ELSE 0
                    END

                    FROM dbo.SchoolMembers
                        WITH (HOLDLOCK)

                    WHERE SchoolID = @SchoolID

                      AND IsPrimary = 1

                      AND IsActive = 1;
                ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                verificationQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.Add(
                                "@SchoolID",
                                SqlDbType.Int
                            ).Value = schoolId;

                            cmd.Parameters.Add(
                                "@NewPrimarySchoolMemberID",
                                SqlDbType.Int
                            ).Value = newPrimarySchoolMemberId;

                            bool verified =
                                Convert.ToInt32(
                                    cmd.ExecuteScalar()) == 1;

                            if (!verified)
                            {
                                transaction.Rollback();

                                return false;
                            }
                        }


                        // =========================================
                        // STEP 7: COMMIT SUCCESSFUL TRANSFER
                        // =========================================

                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        // Roll back incomplete transfer
                        try
                        {
                            if (transaction.Connection != null)
                            {
                                transaction.Rollback();
                            }
                        }
                        catch (Exception rollbackException)
                        {
                            System.Diagnostics.Trace.TraceError(
                                "Membership transfer rollback error: {0}",
                                rollbackException.GetType().Name);
                        }

                        // Allow BLL to handle original exception
                        throw;
                    }
                }
            }
        }
        // =====================================================
        // GET ALL AUTHORIZED SCHOOLS OF CURRENT USER
        // =====================================================

        public DataTable GetMySchools(int userId)
        {
            // Validate authenticated user ID
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.",
                    nameof(userId));
            }

            // Create result table
            DataTable schools = new DataTable();

            const string query = @"

        SELECT

            -- School information
            s.SchoolID,
            s.UDISECode,
            s.SchoolName,
            s.SchoolType,
            s.VillageOrCity,
            s.Taluka,
            s.District,
            s.State,
            s.VerificationStatus,
            s.CreatedAt,
            s.UpdatedAt,

            -- School membership information
            sm.SchoolMemberID,
            sm.UserID,
            sm.Designation,
            sm.IsPrimary,
            sm.IsActive,
            sm.JoinedAt

        FROM dbo.SchoolMembers AS sm

        INNER JOIN dbo.Schools AS s
            ON sm.SchoolID = s.SchoolID

        INNER JOIN dbo.Users AS u
            ON sm.UserID = u.UserID

        WHERE sm.UserID = @UserID

          -- Only active school memberships
          AND sm.IsActive = 1

          -- Only active user accounts
          AND u.IsActive = 1

          -- Verify active School Representative role
          AND EXISTS
          (
              SELECT 1

              FROM dbo.UserRoles AS ur

              INNER JOIN dbo.Roles AS r
                  ON ur.RoleID = r.RoleID

              WHERE ur.UserID = sm.UserID

                AND r.IsActive = 1

                AND r.RoleName = @RoleName
          )

        -- Display primary memberships first
        ORDER BY
            sm.IsPrimary DESC,
            s.SchoolName ASC,
            s.SchoolID ASC;
    ";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    // Authenticated user ID
                    cmd.Parameters.Add(
                        "@UserID",
                        SqlDbType.Int
                    ).Value = userId;

                    // Required user role
                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    // Open SQL Server connection
                    con.Open();

                    // Execute query and load school records
                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        schools.Load(reader);
                    }
                }
            }

            // Return authorized schools
            return schools;
        }

        // =====================================================
        // GET SCHOOL APPROVAL QUEUE
        // =====================================================

        // Only the active primary representative may read the current correction request.
        public DataRow GetSchoolCorrectionRequest(int schoolId, int userId)
        {
            if (schoolId <= 0 || userId <= 0)
                return null;

            const string sql = @"
                SELECT s.SchoolID, s.VerificationStatus, s.RowVersion,
                       h.ApprovalHistoryID, h.ReviewRemarks, h.ReviewedAt
                FROM dbo.Schools AS s
                INNER JOIN dbo.SchoolApprovalHistory AS h
                    ON h.SchoolID = s.SchoolID
                   AND h.ApprovalHistoryID = (
                       SELECT TOP (1) lastReview.ApprovalHistoryID
                       FROM dbo.SchoolApprovalHistory AS lastReview
                       WHERE lastReview.SchoolID = s.SchoolID
                       ORDER BY lastReview.ReviewedAt DESC, lastReview.ApprovalHistoryID DESC
                   )
                WHERE s.SchoolID = @SchoolID
                  AND s.VerificationStatus = N'ChangesRequested'
                  AND h.NewStatus = s.VerificationStatus
                  AND EXISTS (
                      SELECT 1
                      FROM dbo.SchoolMembers AS sm
                      INNER JOIN dbo.Users AS u ON u.UserID = sm.UserID
                      INNER JOIN dbo.UserRoles AS ur ON ur.UserID = u.UserID
                      INNER JOIN dbo.Roles AS r ON r.RoleID = ur.RoleID
                      WHERE sm.SchoolID = s.SchoolID AND sm.UserID = @UserID
                        AND sm.IsActive = 1 AND sm.IsPrimary = 1
                        AND u.IsActive = 1 AND r.IsActive = 1
                        AND r.RoleName = N'School Representative'
                  );";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@SchoolID", SqlDbType.Int).Value = schoolId;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                con.Open();
                DataTable result = new DataTable();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    result.Load(reader);
                }
                return result.Rows.Count == 1 ? result.Rows[0] : null;
            }
        }

        public DataTable GetSchoolApprovalQueue(int reviewerUserId)
        {
            // Validate authenticated reviewer ID
            if (reviewerUserId <= 0)
            {
                throw new ArgumentException(
                    "Invalid reviewer user ID.",
                    nameof(reviewerUserId));
            }

            // Create result table
            DataTable schools = new DataTable();

            const string query = @"

        SELECT

            -- =========================================
            -- SCHOOL INFORMATION
            -- =========================================

            s.SchoolID,

            s.UDISECode,

            s.SchoolName,

            s.SchoolType,

            s.VillageOrCity,

            s.Taluka,

            s.District,

            s.State,

            s.VerificationStatus,

            s.CreatedAt,

            s.UpdatedAt,


            -- =========================================
            -- PRIMARY REPRESENTATIVE INFORMATION
            -- =========================================

            sm.SchoolMemberID,

            sm.UserID AS RepresentativeUserID,

            representative.FullName AS RepresentativeName,

            sm.Designation,

            sm.JoinedAt AS RepresentativeJoinedAt


        FROM dbo.Schools AS s


        -- Retrieve active primary school membership
        LEFT JOIN dbo.SchoolMembers AS sm

            ON sm.SchoolID = s.SchoolID

            AND sm.IsPrimary = 1

            AND sm.IsActive = 1


        -- Retrieve primary representative information
        LEFT JOIN dbo.Users AS representative

            ON representative.UserID = sm.UserID


        WHERE

            -- =========================================
            -- VERIFY REVIEWER AUTHORIZATION
            -- =========================================

            EXISTS
            (
                SELECT 1

                FROM dbo.Users AS reviewer

                INNER JOIN dbo.UserRoles AS ur
                    ON ur.UserID = reviewer.UserID

                INNER JOIN dbo.Roles AS r
                    ON r.RoleID = ur.RoleID

                WHERE reviewer.UserID = @ReviewerUserID

                  AND reviewer.IsActive = 1

                  AND r.IsActive = 1

                  AND
                  (
                      r.RoleName = @AdministratorRole

                      OR r.RoleName = @VerifierRole
                  )
            )


            -- =========================================
            -- PREVENT REVIEWING OWN SCHOOL
            -- =========================================

            AND NOT EXISTS
            (
                SELECT 1

                FROM dbo.SchoolMembers AS ownMembership

                WHERE ownMembership.SchoolID = s.SchoolID

                  AND ownMembership.UserID = @ReviewerUserID

                  AND ownMembership.IsActive = 1
            )


            -- =========================================
            -- VALID SCHOOL VERIFICATION STATUSES
            -- =========================================

            AND s.VerificationStatus IN
            (
                N'Pending',
                N'Approved',
                N'Rejected',
                N'ChangesRequested'
            )


        -- =========================================
        -- REVIEW PRIORITY AND SORTING
        -- =========================================

        ORDER BY

            CASE s.VerificationStatus

                WHEN N'Pending' THEN 1

                WHEN N'ChangesRequested' THEN 2

                WHEN N'Approved' THEN 3

                WHEN N'Rejected' THEN 4

                ELSE 5

            END,

            -- Oldest pending registrations first
            CASE
                WHEN s.VerificationStatus = N'Pending'
                THEN s.CreatedAt
            END ASC,

            -- Latest remaining registrations first
            s.CreatedAt DESC,

            -- Stable ordering
            s.SchoolID ASC;
    ";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    // Configure command
                    cmd.CommandType = CommandType.Text;

                    // Authenticated reviewer user ID
                    cmd.Parameters.Add(
                        "@ReviewerUserID",
                        SqlDbType.Int
                    ).Value = reviewerUserId;

                    // Administrator role
                    cmd.Parameters.Add(
                        "@AdministratorRole",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "Administrator";

                    // Verifier role
                    cmd.Parameters.Add(
                        "@VerifierRole",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "Verifier";

                    // Open SQL Server connection
                    con.Open();

                    // Execute query
                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        schools.Load(reader);
                    }
                }
            }

            // Return authorized school approval records
            return schools;
        }

        // userId must come from the authenticated session in SchoolBLL.
        // Zero rows means unavailable or unauthorized. Never expose which one.
        // The first row contains the school summary, and every row is a timeline event.
        public DataTable GetSchoolApprovalHistory(int schoolId, int userId)
        {
            if (schoolId <= 0)
                throw new ArgumentOutOfRangeException(nameof(schoolId));
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            const string sql = @"
;WITH AccessInfo AS
(
    SELECT s.SchoolID, s.SchoolName, s.UDISECode, s.CreatedAt, s.VerificationStatus,
        CASE
          WHEN EXISTS (
              SELECT 1 FROM dbo.SchoolMembers sm
              WHERE sm.SchoolID = s.SchoolID AND sm.UserID = @UserID
                AND sm.IsActive = 1 AND sm.IsPrimary = 1
          ) AND EXISTS (
              SELECT 1 FROM dbo.UserRoles ur
              JOIN dbo.Roles r ON r.RoleID = ur.RoleID
              WHERE ur.UserID = @UserID AND r.IsActive = 1
                AND r.RoleName = N'School Representative'
          ) THEN N'Representative'
          WHEN NOT EXISTS (
              SELECT 1 FROM dbo.SchoolMembers sm
              WHERE sm.SchoolID = s.SchoolID AND sm.UserID = @UserID AND sm.IsActive = 1
          ) AND EXISTS (
              SELECT 1 FROM dbo.UserRoles ur
              JOIN dbo.Roles r ON r.RoleID = ur.RoleID
              WHERE ur.UserID = @UserID AND r.IsActive = 1
                AND r.RoleName IN (N'Administrator', N'Verifier')
          ) THEN N'Reviewer'
        END AS AccessMode
    FROM dbo.Schools s
    WHERE s.SchoolID = @SchoolID
      AND s.VerificationStatus IN (N'Pending',N'Approved',N'Rejected',N'ChangesRequested')
      AND EXISTS (SELECT 1 FROM dbo.Users u WHERE u.UserID = @UserID AND u.IsActive = 1)
),
Events AS
(
    SELECT s.SchoolID, s.CreatedAt AS EventAt, 0 AS EventType, 0 AS EventID,
           0 AS ReviewOrder, N'Registered' AS Kind,
           CAST(NULL AS nvarchar(30)) AS OldStatus, N'Pending' AS NewStatus,
           CAST(NULL AS nvarchar(1000)) AS ReviewRemarks
    FROM dbo.Schools s WHERE s.SchoolID = @SchoolID

    UNION ALL

    SELECT h.SchoolID, h.ReviewedAt, 1, h.ApprovalHistoryID, h.ApprovalHistoryID,
           h.NewStatus, h.OldStatus, h.NewStatus, h.ReviewRemarks
    FROM dbo.SchoolApprovalHistory h WHERE h.SchoolID = @SchoolID

    UNION ALL

    SELECT sr.SchoolID, sr.SubmittedAt, 2, sr.ResubmissionID, sr.ApprovalHistoryID,
           N'Resubmitted', sr.OldStatus, sr.NewStatus, NULL
    FROM dbo.SchoolResubmissions sr WHERE sr.SchoolID = @SchoolID
)
SELECT a.SchoolID, a.SchoolName, a.UDISECode, a.CreatedAt,
       a.VerificationStatus, a.AccessMode,
       SUM(CASE WHEN e.EventType = 1 THEN 1 ELSE 0 END) OVER () AS ReviewCount,
       SUM(CASE WHEN e.EventType = 2 THEN 1 ELSE 0 END) OVER () AS ResubmissionCount,
       e.EventID, e.EventAt, e.Kind, e.OldStatus, e.NewStatus AS StatusCode,
       e.ReviewRemarks,
       CASE e.Kind
           WHEN N'Registered' THEN N'School Registered'
           WHEN N'Approved' THEN N'School Approved'
           WHEN N'Rejected' THEN N'School Rejected'
           WHEN N'ChangesRequested' THEN N'Changes Requested'
           WHEN N'Resubmitted' THEN N'School Resubmitted'
           ELSE N'Status Updated'
       END AS EventTitle,
       CASE WHEN e.OldStatus = N'ChangesRequested' THEN N'Changes Requested'
            ELSE COALESCE(e.OldStatus, N'') END AS OldStatusText,
       CASE WHEN e.NewStatus = N'ChangesRequested' THEN N'Changes Requested'
            ELSE e.NewStatus END AS NewStatusText
FROM AccessInfo a
JOIN Events e ON e.SchoolID = a.SchoolID
WHERE a.AccessMode IS NOT NULL
ORDER BY e.EventAt, e.ReviewOrder, e.EventType, e.EventID;";

            DataTable history = new DataTable("SchoolApprovalHistory");
            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@SchoolID", SqlDbType.Int).Value = schoolId;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                con.Open();
                adapter.Fill(history);
            }

            // Raw dates stay in UTC. Format only the display fields for the IST timeline.
            history.Columns.Add("EventDateText", typeof(string));
            history.Columns.Add("RegisteredAtText", typeof(string));
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            foreach (DataRow row in history.Rows)
            {
                row["EventDateText"] = Convert.ToDateTime(row["EventAt"], culture)
                    .AddMinutes(330).ToString("dd MMM yyyy, hh:mm tt", culture);
                row["RegisteredAtText"] = Convert.ToDateTime(row["CreatedAt"], culture)
                    .AddMinutes(330).ToString("dd MMM yyyy", culture);
            }
            return history;
        }

        public DataRow GetSchoolApprovalDetails(int schoolId, int reviewerUserId)
        {
            if (schoolId <= 0)
                throw new ArgumentOutOfRangeException(nameof(schoolId));

            if (reviewerUserId <= 0)
                throw new ArgumentOutOfRangeException(nameof(reviewerUserId));

            const string query = @"
                SELECT TOP (2)
                    s.SchoolID, s.UDISECode, s.SchoolName, s.SchoolType,
                    s.Address, s.VillageOrCity, s.Taluka, s.District,
                    s.State, s.Pincode, s.ContactNumber,
                    s.VerificationStatus, s.CreatedAt, s.UpdatedAt, s.RowVersion,
                    sm.SchoolMemberID, sm.UserID AS RepresentativeUserID,
                    rep.FullName AS RepresentativeName, sm.Designation,
                    sm.JoinedAt AS RepresentativeJoinedAt
                FROM dbo.Schools AS s
                LEFT JOIN dbo.SchoolMembers AS sm
                    ON sm.SchoolID = s.SchoolID
                   AND sm.IsPrimary = 1 AND sm.IsActive = 1
                LEFT JOIN dbo.Users AS rep ON rep.UserID = sm.UserID
                WHERE s.SchoolID = @SchoolID
                  AND s.VerificationStatus IN
                      (N'Pending', N'Approved', N'Rejected', N'ChangesRequested')
                  AND EXISTS
                  (
                      SELECT 1
                      FROM dbo.Users AS reviewer
                      INNER JOIN dbo.UserRoles AS ur ON ur.UserID = reviewer.UserID
                      INNER JOIN dbo.Roles AS r ON r.RoleID = ur.RoleID
                      WHERE reviewer.UserID = @ReviewerUserID
                        AND reviewer.IsActive = 1 AND r.IsActive = 1
                        AND r.RoleName IN (N'Administrator', N'Verifier')
                  )
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.SchoolMembers AS ownMembership
                      WHERE ownMembership.SchoolID = s.SchoolID
                        AND ownMembership.UserID = @ReviewerUserID
                        AND ownMembership.IsActive = 1
                  );";

            DataTable details = new DataTable();
            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@SchoolID", SqlDbType.Int).Value = schoolId;
                cmd.Parameters.Add("@ReviewerUserID", SqlDbType.Int).Value = reviewerUserId;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    details.Load(reader);
                }
            }

            if (details.Rows.Count > 1)
                throw new InvalidOperationException("Multiple active primary memberships found.");

            return details.Rows.Count == 0 ? null : details.Rows[0];
        }

        public bool ReviewSchoolRegistration(
            int schoolId, int reviewerUserId, string decision,
            string remarks, byte[] expectedRowVersion)
        {
            if (schoolId <= 0 || reviewerUserId <= 0)
                return false;

            if (expectedRowVersion == null || expectedRowVersion.Length != 8)
                return false;

            if (decision != "Approved" && decision != "Rejected" &&
                decision != "ChangesRequested")
                return false;

            remarks = (remarks ?? string.Empty).Trim();
            if (remarks.Length > 500 ||
                (decision != "Approved" && remarks.Length == 0))
                return false;

            const string sql = @"
                SET NOCOUNT ON;
                SET XACT_ABORT ON;
                SET @Saved = 0;
                DECLARE @audit TABLE (ApprovalHistoryID int);
                DECLARE @now datetime2(7) = SYSUTCDATETIME();

                UPDATE s
                SET VerificationStatus = @Decision, UpdatedAt = @now
                FROM dbo.Schools AS s
                WHERE s.SchoolID = @SchoolID
                  AND s.VerificationStatus = N'Pending'
                  AND s.RowVersion = @Version
                  AND EXISTS
                  (
                      SELECT 1
                      FROM dbo.Users AS u
                      JOIN dbo.UserRoles AS ur ON ur.UserID = u.UserID
                      JOIN dbo.Roles AS r ON r.RoleID = ur.RoleID
                      WHERE u.UserID = @ReviewerID
                        AND u.IsActive = 1 AND r.IsActive = 1
                        AND r.RoleName IN (N'Administrator', N'Verifier')
                  )
                  AND NOT EXISTS
                  (
                      SELECT 1 FROM dbo.SchoolMembers AS sm
                      WHERE sm.SchoolID = s.SchoolID
                        AND sm.UserID = @ReviewerID AND sm.IsActive = 1
                  );

                -- The guarded update can succeed only from Pending.
                IF @@ROWCOUNT <> 1 RETURN;

                INSERT INTO dbo.SchoolApprovalHistory
                    (SchoolID, OldStatus, NewStatus, ReviewedBy, ReviewRemarks, ReviewedAt)
                OUTPUT INSERTED.ApprovalHistoryID INTO @audit (ApprovalHistoryID)
                VALUES
                    (@SchoolID, N'Pending', @Decision, @ReviewerID, @Remarks, @now);

                -- Verify both persisted values inside this transaction, including trigger effects.
                IF (SELECT COUNT(*) FROM @audit) <> 1 RETURN;
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM @audit a
                    INNER JOIN dbo.SchoolApprovalHistory h
                        ON h.ApprovalHistoryID = a.ApprovalHistoryID
                    INNER JOIN dbo.Schools s ON s.SchoolID = h.SchoolID
                    WHERE s.SchoolID = @SchoolID
                      AND s.VerificationStatus = @Decision
                      AND h.OldStatus = N'Pending'
                      AND h.NewStatus = @Decision
                      AND h.ReviewedBy = @ReviewerID
                ) RETURN;

                SET @Saved = 1;";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand cmd = new SqlCommand(sql, con, tx))
                {
                    cmd.Parameters.Add("@SchoolID", SqlDbType.Int).Value = schoolId;
                    cmd.Parameters.Add("@ReviewerID", SqlDbType.Int).Value = reviewerUserId;
                    cmd.Parameters.Add("@Decision", SqlDbType.NVarChar, 30).Value = decision;
                    cmd.Parameters.Add("@Version", SqlDbType.Binary, 8).Value = expectedRowVersion;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 1000).Value =
                        remarks.Length == 0 ? (object)DBNull.Value : remarks;

                    SqlParameter saved = cmd.Parameters.Add("@Saved", SqlDbType.Bit);
                    saved.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();

                    if (!(saved.Value is bool) || !(bool)saved.Value)
                    {
                        tx.Rollback();
                        return false;
                    }

                    tx.Commit();
                    return true;
                }
            }
        }

        private static object GetDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
        // =====================================================
        // ACTIVATE / DEACTIVATE SCHOOL MEMBER
        // =====================================================

        public bool UpdateSchoolMemberStatus(
            int schoolId,
            int schoolMemberId,
            int currentUserId,
            bool isActive)
        {
            // Validate school ID
            if (schoolId <= 0)
            {
                throw new ArgumentException(
                    "Invalid school ID.");
            }

            // Validate school member ID
            if (schoolMemberId <= 0)
            {
                throw new ArgumentException(
                    "Invalid school member ID.");
            }

            // Validate authenticated user ID
            if (currentUserId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.");
            }

            const string query = @"

        SET NOCOUNT ON;

        DECLARE @UpdatedMembers TABLE
        (
            SchoolMemberID INT NOT NULL
        );

        UPDATE targetMember

        SET IsActive = @IsActive

        OUTPUT INSERTED.SchoolMemberID

        INTO @UpdatedMembers
        (
            SchoolMemberID
        )

        FROM dbo.SchoolMembers AS targetMember

        WHERE targetMember.SchoolID = @SchoolID

          AND targetMember.SchoolMemberID = @SchoolMemberID

          -- Prevent changing own membership status
          AND targetMember.UserID <> @CurrentUserID

          -- Protect primary membership
          AND targetMember.IsPrimary = 0

          -- Prevent unnecessary updates
          AND targetMember.IsActive <> @IsActive

          -- Verify authorized primary representative
          AND EXISTS
          (
              SELECT 1

              FROM dbo.SchoolMembers AS currentMember

              INNER JOIN dbo.Users AS u
                  ON currentMember.UserID = u.UserID

              INNER JOIN dbo.UserRoles AS ur
                  ON u.UserID = ur.UserID

              INNER JOIN dbo.Roles AS r
                  ON ur.RoleID = r.RoleID

              WHERE currentMember.SchoolID =
                    targetMember.SchoolID

                AND currentMember.UserID = @CurrentUserID

                AND currentMember.IsActive = 1

                AND currentMember.IsPrimary = 1

                AND u.IsActive = 1

                AND r.IsActive = 1

                AND r.RoleName = @RoleName
          )

          -- Reactivation requires an eligible user
          AND
          (
              @IsActive = 0

              OR EXISTS
              (
                  SELECT 1

                  FROM dbo.Users AS targetUser

                  INNER JOIN dbo.UserRoles AS targetUserRole
                      ON targetUser.UserID =
                         targetUserRole.UserID

                  INNER JOIN dbo.Roles AS targetRole
                      ON targetUserRole.RoleID =
                         targetRole.RoleID

                  WHERE targetUser.UserID =
                        targetMember.UserID

                    AND targetUser.IsActive = 1

                    AND targetRole.IsActive = 1

                    AND targetRole.RoleName = @RoleName
              )
          );

        SELECT SchoolMemberID
        FROM @UpdatedMembers;
    ";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    // School ID
                    cmd.Parameters.Add(
                        "@SchoolID",
                        SqlDbType.Int
                    ).Value = schoolId;

                    // Target school member ID
                    cmd.Parameters.Add(
                        "@SchoolMemberID",
                        SqlDbType.Int
                    ).Value = schoolMemberId;

                    // Authenticated user ID
                    cmd.Parameters.Add(
                        "@CurrentUserID",
                        SqlDbType.Int
                    ).Value = currentUserId;

                    // Required role
                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    // Requested membership status
                    cmd.Parameters.Add(
                        "@IsActive",
                        SqlDbType.Bit
                    ).Value = isActive;

                    // Open database connection
                    con.Open();

                    // Execute status update
                    object result = cmd.ExecuteScalar();

                    // Update failed, status unchanged
                    // or permission denied
                    if (result == null ||
                        result == DBNull.Value)
                    {
                        return false;
                    }

                    // Confirm correct membership was updated
                    return Convert.ToInt32(result) ==
                           schoolMemberId;
                }
            }
        }
        // Retrieve school profile for an authorized member
        public SchoolModel GetSchoolProfile(
            int schoolId,
            int userId,
            out SchoolMemberModel member,
            out string representativeName)
        {
            member = null;
            representativeName = null;

            if (schoolId <= 0 || userId <= 0)
                return null;

            SchoolModel school = null;

            const string query = @"
        SELECT
            s.SchoolID,
            s.UDISECode,
            s.SchoolName,
            s.SchoolType,
            s.Address,
            s.VillageOrCity,
            s.Taluka,
            s.District,
            s.State,
            s.Pincode,
            s.ContactNumber,
            s.VerificationStatus,
            s.CreatedAt,
            s.UpdatedAt,
            s.RowVersion,

            sm.SchoolMemberID,
            sm.UserID,
            sm.Designation,
            sm.IsPrimary,
            sm.IsActive,
            sm.JoinedAt,

            u.FullName

        FROM dbo.Schools s

        INNER JOIN dbo.SchoolMembers sm
            ON s.SchoolID = sm.SchoolID

        INNER JOIN dbo.Users u
            ON sm.UserID = u.UserID

        WHERE s.SchoolID = @SchoolID
          AND sm.UserID = @UserID
          AND sm.IsActive = 1
          AND u.IsActive = 1

          AND EXISTS
          (
              SELECT 1
              FROM dbo.UserRoles ur

              INNER JOIN dbo.Roles r
                  ON ur.RoleID = r.RoleID

              WHERE ur.UserID = u.UserID
                AND r.RoleName = @RoleName
                AND r.IsActive = 1
          );";

            using (SqlConnection con =
                DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@SchoolID",
                        SqlDbType.Int
                    ).Value = schoolId;

                    cmd.Parameters.Add(
                        "@UserID",
                        SqlDbType.Int
                    ).Value = userId;

                    cmd.Parameters.Add(
                        "@RoleName",
                        SqlDbType.NVarChar,
                        50
                    ).Value = "School Representative";

                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // School information
                            school = new SchoolModel
                            {
                                SchoolID = Convert.ToInt32(
                                    reader["SchoolID"]),

                                UDISECode = Convert.ToString(
                                    reader["UDISECode"]),

                                SchoolName = Convert.ToString(
                                    reader["SchoolName"]),

                                SchoolType = Convert.ToString(
                                    reader["SchoolType"]),

                                Address = Convert.ToString(
                                    reader["Address"]),

                                VillageOrCity =
                                    reader["VillageOrCity"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["VillageOrCity"]),

                                Taluka = Convert.ToString(
                                    reader["Taluka"]),

                                District = Convert.ToString(
                                    reader["District"]),

                                State = Convert.ToString(
                                    reader["State"]),

                                Pincode =
                                    reader["Pincode"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["Pincode"]),

                                ContactNumber =
                                    reader["ContactNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["ContactNumber"]),

                                VerificationStatus = Convert.ToString(
                                    reader["VerificationStatus"]),

                                CreatedAt = Convert.ToDateTime(
                                    reader["CreatedAt"]),

                                UpdatedAt =
                                    reader["UpdatedAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["UpdatedAt"]),

                                RowVersion = (byte[])reader["RowVersion"]
                            };

                            // School membership information
                            member = new SchoolMemberModel
                            {
                                SchoolMemberID = Convert.ToInt32(
                                    reader["SchoolMemberID"]),

                                SchoolID = Convert.ToInt32(
                                    reader["SchoolID"]),

                                UserID = Convert.ToInt32(
                                    reader["UserID"]),

                                Designation =
                                    reader["Designation"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["Designation"]),

                                IsPrimary = Convert.ToBoolean(
                                    reader["IsPrimary"]),

                                IsActive = Convert.ToBoolean(
                                    reader["IsActive"]),

                                JoinedAt = Convert.ToDateTime(
                                    reader["JoinedAt"])
                            };

                            // Representative name
                            representativeName =
                                Convert.ToString(reader["FullName"]);
                        }
                    }
                }
            }

            return school;
        }
    }
}