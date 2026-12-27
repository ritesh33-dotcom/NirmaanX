using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net.Mail;
using System.Text.RegularExpressions;
using NirmaanX.Web.DAL;
using NirmaanX.Web.Helpers;
using NirmaanX.Web.Models;
namespace NirmaanX.Web.BLL
{
    public class SchoolBLL
    {
        private readonly SchoolDAL schoolDAL =
            new SchoolDAL();

        // Register a new school
        public bool TryRegisterSchool(
            SchoolModel school,
            string designation,
            out int schoolId,
            out string message)
        {
            schoolId = 0;
            message = string.Empty;

            // Check login and role
            if (!SessionHelper.IsLoggedIn() ||
                !SessionHelper.HasRole("School Representative"))
            {
                message = "You are not authorized to register a school.";
                return false;
            }

            int userId = SessionHelper.GetUserID();

            if (userId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Check school information
            if (school == null)
            {
                message = "School details are required.";
                return false;
            }

            SchoolModel validatedSchool;
            string validatedDesignation;

            try
            {
                // Validate school details
                validatedSchool = new SchoolModel
                {
                    UDISECode = Required(
                        school.UDISECode,
                        "UDISE code", 11),

                    SchoolName = Required(
                        school.SchoolName,
                        "School name", 200),

                    SchoolType = Required(
                        school.SchoolType,
                        "School type", 60),

                    Address = Required(
                        school.Address,
                        "Address", 300),

                    VillageOrCity = Optional(
                        school.VillageOrCity,
                        "Village/City", 100),

                    Taluka = Required(
                        school.Taluka,
                        "Taluka", 100),

                    District = Required(
                        school.District,
                        "District", 100),

                    State = Required(
                        school.State,
                        "State", 100),

                    Pincode = Optional(
                        school.Pincode,
                        "Pincode", 6),

                    ContactNumber = Optional(
                        school.ContactNumber,
                        "Contact number", 15)
                };

                validatedDesignation = Optional(
                    designation,
                    "Designation", 100);

                // Validate UDISE code
                if (!Regex.IsMatch(
                    validatedSchool.UDISECode,
                    @"\A[0-9]{11}\z"))
                {
                    message =
                        "UDISE code must contain exactly 11 digits.";

                    return false;
                }

                // Validate pincode
                if (validatedSchool.Pincode != null &&
                    !Regex.IsMatch(
                        validatedSchool.Pincode,
                        @"\A[0-9]{6}\z"))
                {
                    message =
                        "Pincode must contain exactly 6 digits.";

                    return false;
                }
            }
            catch (ArgumentException ex)
            {
                message = ex.Message;
                return false;
            }

            try
            {
                // Register school through DAL
                schoolId = schoolDAL.RegisterSchool(
                    validatedSchool,
                    userId,
                    validatedDesignation);

                message =
                    "School registered successfully. Approval is pending.";

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to register a school.";

                return false;
            }
            catch (SqlException ex)
            {
                // Handle duplicate database records
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    message =
                        "A duplicate record was detected. Please verify the UDISE code.";

                    return false;
                }

                Trace.TraceError(
                    "School registration SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to register school. Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "School registration error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }
        // Update school profile
        private static bool SameProfileText(string a, string b)
        {
            return string.Equals((a ?? "").Trim().Replace("\r\n", "\n"),
                (b ?? "").Trim().Replace("\r\n", "\n"), StringComparison.Ordinal);
        }

        public bool TryUpdateSchoolProfile(
            SchoolModel school,
            out string message)
        {
            return TrySaveProfile(school, null, out message);
        }

        public bool TryResubmitSchoolProfile(SchoolModel school, int requestId, out string message)
        {
            if (requestId <= 0)
            {
                message = "Reopen the correction request from My Schools.";
                return false;
            }
            return TrySaveProfile(school, requestId, out message);
        }

        private bool TrySaveProfile(SchoolModel school, int? requestId, out string message)
        {
            message = string.Empty;

            // Check authenticated session
            if (!SessionHelper.IsLoggedIn())
            {
                message = "Please login to update your school profile.";
                return false;
            }

            // Verify user role
            if (!SessionHelper.HasRole("School Representative"))
            {
                message = "You are not authorized to edit this profile.";
                return false;
            }

            // Retrieve authenticated user ID
            int userId = SessionHelper.GetUserID();

            if (userId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Validate school details
            if (school == null || school.SchoolID <= 0)
            {
                message = "Invalid school information.";
                return false;
            }

            // Validate original RowVersion
            if (school.RowVersion == null ||
                school.RowVersion.Length != 8)
            {
                message = "Invalid profile version. Please reload the page.";
                return false;
            }

            SchoolModel validatedSchool;

            try
            {
                // Validate editable fields
                validatedSchool = new SchoolModel
                {
                    SchoolID = school.SchoolID,

                    SchoolName = Required(
                        school.SchoolName,
                        "School name", 200),

                    SchoolType = Required(
                        school.SchoolType,
                        "School type", 60),

                    Address = Required(
                        school.Address,
                        "Address", 300),

                    VillageOrCity = Optional(
                        school.VillageOrCity,
                        "Village/City", 100),

                    Taluka = Required(
                        school.Taluka,
                        "Taluka", 100),

                    District = Required(
                        school.District,
                        "District", 100),

                    State = Required(
                        school.State,
                        "State", 100),

                    Pincode = Optional(
                        school.Pincode,
                        "Pincode", 6),

                    ContactNumber = Optional(
                        school.ContactNumber,
                        "Contact number", 15),

                    RowVersion = (byte[])school.RowVersion.Clone()
                };

                // Validate pincode
                if (validatedSchool.Pincode != null &&
                    !Regex.IsMatch(
                        validatedSchool.Pincode,
                        @"\A[0-9]{6}\z"))
                {
                    message =
                        "Pincode must contain exactly 6 digits.";

                    return false;
                }
            }
            catch (ArgumentException ex)
            {
                message = ex.Message;
                return false;
            }

            try
            {
                // Retrieve current school and membership
                SchoolMemberModel member;
                string representativeName;

                SchoolModel existingSchool =
                    schoolDAL.GetSchoolProfile(
                        school.SchoolID,
                        userId,
                        out member,
                        out representativeName);

                // Verify school access
                if (existingSchool == null ||
                    member == null ||
                    !member.IsActive ||
                    member.UserID != userId ||
                    member.SchoolID != school.SchoolID)
                {
                    message =
                        "School profile not found or access denied.";

                    return false;
                }

                // Only primary representative can edit
                if (!member.IsPrimary)
                {
                    message =
                        "Only the primary representative can edit this profile.";

                    return false;
                }

                string expectedStatus = requestId.HasValue ? "ChangesRequested" : "Pending";
                if (!string.Equals(existingSchool.VerificationStatus, expectedStatus, StringComparison.Ordinal)
                    || existingSchool.RowVersion == null
                    || !System.Linq.Enumerable.SequenceEqual(existingSchool.RowVersion, validatedSchool.RowVersion))
                {
                    message = "The profile has changed. Reopen it from My Schools.";
                    return false;
                }

                if (requestId.HasValue &&
                    SameProfileText(existingSchool.SchoolName, validatedSchool.SchoolName) &&
                    SameProfileText(existingSchool.SchoolType, validatedSchool.SchoolType) &&
                    SameProfileText(existingSchool.Address, validatedSchool.Address) &&
                    SameProfileText(existingSchool.VillageOrCity, validatedSchool.VillageOrCity) &&
                    SameProfileText(existingSchool.Taluka, validatedSchool.Taluka) &&
                    SameProfileText(existingSchool.District, validatedSchool.District) &&
                    SameProfileText(existingSchool.State, validatedSchool.State) &&
                    SameProfileText(existingSchool.Pincode, validatedSchool.Pincode) &&
                    SameProfileText(existingSchool.ContactNumber, validatedSchool.ContactNumber))
                {
                    message = "Make the requested correction before resubmitting.";
                    return false;
                }

                bool updated = requestId.HasValue
                    ? schoolDAL.ResubmitSchoolProfile(validatedSchool, userId, requestId.Value)
                    : schoolDAL.UpdateSchoolProfile(validatedSchool, userId);

                if (!updated)
                {
                    message =
                        "The school profile or your access has changed. " +
                        "Please reload the page and try again.";

                    return false;
                }

                // Preserve updated concurrency token
                school.RowVersion =
                    (byte[])validatedSchool.RowVersion.Clone();

                message = requestId.HasValue
                    ? "Corrections saved. Your school is pending verification."
                    : "School profile updated successfully.";

                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("Profile save SQL " + ex.Number + " line " + ex.LineNumber);
                Trace.TraceError(
                    "School profile update SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to update school profile. Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "School profile update error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }
        // Retrieve school members for an authorized user
        public bool TryGetSchoolMembers(
            int schoolId,
            out DataTable members,
            out string message)
        {
            members = null;
            message = string.Empty;

            // Verify authenticated session
            if (!SessionHelper.IsLoggedIn())
            {
                message = "Please login to view school members.";
                return false;
            }

            // Verify School Representative role
            if (!SessionHelper.HasRole("School Representative"))
            {
                message =
                    "You are not authorized to view school members.";

                return false;
            }

            // Retrieve authenticated user ID
            int userId = SessionHelper.GetUserID();

            if (userId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Validate school ID
            if (schoolId <= 0)
            {
                message = "Invalid school selection.";
                return false;
            }

            try
            {
                // Retrieve authorized school members
                DataTable result =
                    schoolDAL.GetSchoolMembers(
                        schoolId,
                        userId);

                // Reject missing or unauthorized school access
                if (result == null || result.Rows.Count == 0)
                {
                    message =
                        "School members unavailable or access denied.";

                    return false;
                }

                // Verify that all records belong to this school
                foreach (DataRow row in result.Rows)
                {
                    if (Convert.ToInt32(row["SchoolID"]) != schoolId)
                    {
                        message =
                            "Unable to verify school membership.";

                        return false;
                    }
                }

                members = result;

                return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "School members SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to retrieve school members. Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "School members retrieval error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }

        // Add an existing registered user as a school member
        public bool TryAddSchoolMember(
            int schoolId,
            string email,
            string designation,
            out string message)
        {
            message = string.Empty;

            // Verify authenticated session
            if (!SessionHelper.IsLoggedIn())
            {
                message =
                    "Please login to add school members.";

                return false;
            }

            // Verify School Representative role
            if (!SessionHelper.HasRole("School Representative"))
            {
                message =
                    "You are not authorized to add school members.";

                return false;
            }

            // Retrieve authenticated user ID
            int currentUserId = SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Validate school ID
            if (schoolId <= 0)
            {
                message = "Invalid school selection.";
                return false;
            }

            // Validate email and designation
            try
            {
                email = Required(
                    email,
                    "Email address",
                    150);

                designation = Optional(
                    designation,
                    "Designation",
                    100);

                // Validate email format
                MailAddress emailAddress =
                    new MailAddress(email);

                if (!string.Equals(
                    emailAddress.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase))
                {
                    message =
                        "Please enter a valid email address.";

                    return false;
                }
            }
            catch (FormatException)
            {
                message =
                    "Please enter a valid email address.";

                return false;
            }
            catch (ArgumentException ex)
            {
                message = ex.Message;
                return false;
            }

            try
            {
                // Retrieve school and current membership
                SchoolMemberModel currentMember;
                string representativeName;

                SchoolModel school =
                    schoolDAL.GetSchoolProfile(
                        schoolId,
                        currentUserId,
                        out currentMember,
                        out representativeName);

                // Verify authorized school access
                if (school == null ||
                    currentMember == null ||
                    !currentMember.IsActive ||
                    currentMember.UserID != currentUserId ||
                    currentMember.SchoolID != schoolId ||
                    school.SchoolID != schoolId)
                {
                    message =
                        "School not found or access denied.";

                    return false;
                }

                // Only primary representative can add members
                if (!currentMember.IsPrimary)
                {
                    message =
                        "Only the primary representative can add members.";

                    return false;
                }

                // Execute Add Member operation through DAL
                int result = schoolDAL.AddSchoolMember(
                    schoolId,
                    currentUserId,
                    email,
                    designation);

                // Successful membership creation
                if (result > 0)
                {
                    message =
                        "School member added successfully.";

                    return true;
                }

                // Handle DAL return values
                switch (result)
                {
                    case -1:

                        message =
                            "No eligible registered school representative was found.";

                        return false;

                    case -2:

                        message =
                            "You cannot add yourself as a new member.";

                        return false;

                    case -3:

                        message =
                            "This user is already an active school member.";

                        return false;

                    case -4:

                        message =
                            "This user's membership is inactive. " +
                            "Please use the reactivation option.";

                        return false;

                    default:

                        message =
                            "Unable to add school member.";

                        return false;
                }
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to add school members.";

                return false;
            }
            catch (SqlException ex)
            {
                // Handle duplicate membership
                if (ex.Number == 2601 ||
                    ex.Number == 2627)
                {
                    message =
                        "This school membership already exists.";

                    return false;
                }

                Trace.TraceError(
                    "Add school member SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to add school member. Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Add school member error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }

        // Update an existing school member's designation
        public bool TryUpdateMemberDesignation(
            int schoolId,
            int schoolMemberId,
            string designation,
            out string message)
        {
            message = string.Empty;

            // Verify authenticated session
            if (!SessionHelper.IsLoggedIn())
            {
                message =
                    "Please login to update member designation.";

                return false;
            }

            // Verify School Representative role
            if (!SessionHelper.HasRole("School Representative"))
            {
                message =
                    "You are not authorized to update member designation.";

                return false;
            }

            // Retrieve authenticated user ID
            int currentUserId = SessionHelper.GetUserID();

            if (currentUserId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Validate school ID
            if (schoolId <= 0)
            {
                message = "Invalid school selection.";
                return false;
            }

            // Validate school member ID
            if (schoolMemberId <= 0)
            {
                message = "Invalid school member selection.";
                return false;
            }

            // Validate designation
            try
            {
                designation = Optional(
                    designation,
                    "Designation",
                    100);
            }
            catch (ArgumentException ex)
            {
                message = ex.Message;
                return false;
            }

            try
            {
                // Retrieve current school membership
                SchoolMemberModel currentMember;

                string representativeName;

                SchoolModel school =
                    schoolDAL.GetSchoolProfile(
                        schoolId,
                        currentUserId,
                        out currentMember,
                        out representativeName);

                // Verify authorized school access
                if (school == null ||
                    currentMember == null ||
                    !currentMember.IsActive ||
                    currentMember.UserID != currentUserId ||
                    currentMember.SchoolID != schoolId ||
                    school.SchoolID != schoolId)
                {
                    message =
                        "School not found or access denied.";

                    return false;
                }

                // Verify primary representative permission
                if (!currentMember.IsPrimary)
                {
                    message =
                        "Only the primary representative can update member designations.";

                    return false;
                }

                // Execute designation update through DAL
                bool updated =
                    schoolDAL.UpdateMemberDesignation(
                        schoolId,
                        schoolMemberId,
                        currentUserId,
                        designation);

                // Check update result
                if (!updated)
                {
                    message =
                        "Member unavailable, inactive or access denied.";

                    return false;
                }

                // Successful update
                message =
                    "Member designation updated successfully.";

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to update member designation.";

                return false;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "Update member designation SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to update member designation. Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Update member designation error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }
        // =====================================================
        // ACTIVATE / DEACTIVATE SCHOOL MEMBER
        // =====================================================

        public bool TryUpdateSchoolMemberStatus(
            int schoolId,
            int schoolMemberId,
            bool isActive,
            out string message)
        {
            message = string.Empty;

            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    message =
                        "Invalid school selection.";

                    return false;
                }

                // Validate target school member ID
                if (schoolMemberId <= 0)
                {
                    message =
                        "Invalid school member selection.";

                    return false;
                }

                // Retrieve authenticated representative's profile
                SchoolModel school;

                SchoolMemberModel currentMember;

                string representativeName;

                // Existing method verifies authentication,
                // role, school access and active membership.
                bool profileLoaded =
                    TryGetSchoolProfile(
                        schoolId,
                        out school,
                        out currentMember,
                        out representativeName,
                        out message);

                if (!profileLoaded)
                {
                    return false;
                }

                // Verify school and membership information
                if (school == null ||
                    currentMember == null ||
                    school.SchoolID != schoolId ||
                    currentMember.SchoolID != schoolId ||
                    !currentMember.IsActive)
                {
                    message =
                        "School membership is unavailable or access denied.";

                    return false;
                }

                // Only primary representatives can manage members
                if (!currentMember.IsPrimary)
                {
                    message =
                        "Only the primary school representative " +
                        "can activate or deactivate members.";

                    return false;
                }

                // Prevent changing own membership status
                if (currentMember.SchoolMemberID == schoolMemberId)
                {
                    message =
                        "You cannot change your own membership status.";

                    return false;
                }

                // Retrieve authenticated user ID
                int currentUserId = currentMember.UserID;

                if (currentUserId <= 0)
                {
                    message =
                        "Invalid user session. Please log in again.";

                    return false;
                }

                // Execute database operation through existing DAL
                bool updated =
                    schoolDAL.UpdateSchoolMemberStatus(
                        schoolId,
                        schoolMemberId,
                        currentUserId,
                        isActive);

                // Handle unsuccessful status update
                if (!updated)
                {
                    if (isActive)
                    {
                        message =
                            "Unable to activate the member. " +
                            "The member may already be active, " +
                            "ineligible or unavailable.";
                    }
                    else
                    {
                        message =
                            "Unable to deactivate the member. " +
                            "The member may already be inactive, " +
                            "protected or unavailable.";
                    }

                    return false;
                }

                // Return success notification
                message = isActive
                    ? "School member activated successfully."
                    : "School member deactivated successfully.";

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to manage school members.";

                return false;
            }
            catch (ArgumentException)
            {
                message =
                    "Invalid school or member information.";

                return false;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "School member status SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to update the membership status. " +
                    "Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "School member status error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";

                return false;
            }
        }
        // =====================================================
        // TRANSFER PRIMARY SCHOOL MEMBERSHIP
        // =====================================================

        public bool TryTransferPrimaryMembership(
            int schoolId,
            int newPrimarySchoolMemberId,
            out string message)
        {
            message = string.Empty;

            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    message =
                        "Invalid school selection.";

                    return false;
                }

                // Validate selected school member ID
                if (newPrimarySchoolMemberId <= 0)
                {
                    message =
                        "Invalid school member selection.";

                    return false;
                }

                // Retrieve authenticated representative's profile
                SchoolModel school;

                SchoolMemberModel currentMember;

                string representativeName;

                // Verify authentication, role and school access
                bool profileLoaded =
                    TryGetSchoolProfile(
                        schoolId,
                        out school,
                        out currentMember,
                        out representativeName,
                        out message);

                if (!profileLoaded)
                {
                    return false;
                }

                // Verify school and membership information
                if (school == null ||
                    currentMember == null ||
                    school.SchoolID != schoolId ||
                    currentMember.SchoolID != schoolId)
                {
                    message =
                        "School information is unavailable or access denied.";

                    return false;
                }

                // Verify active membership
                if (!currentMember.IsActive)
                {
                    message =
                        "Your school membership is inactive.";

                    return false;
                }

                // Only primary representative can transfer ownership
                if (!currentMember.IsPrimary)
                {
                    message =
                        "Only the primary school representative " +
                        "can transfer primary membership.";

                    return false;
                }

                // Prevent self-transfer
                if (currentMember.SchoolMemberID ==
                    newPrimarySchoolMemberId)
                {
                    message =
                        "You cannot transfer primary membership to yourself.";

                    return false;
                }

                // Retrieve authenticated user ID
                int currentUserId =
                    currentMember.UserID;

                // Validate authenticated user
                if (currentUserId <= 0 ||
                    currentUserId != SessionHelper.GetUserID())
                {
                    message =
                        "Invalid user session. Please log in again.";

                    return false;
                }

                // Execute primary membership transfer through DAL
                // DAL verifies target eligibility and performs
                // the transfer inside a database transaction.

                bool transferred =
                    schoolDAL.TransferPrimaryMembership(
                        schoolId,
                        newPrimarySchoolMemberId,
                        currentUserId);

                // Handle unsuccessful transfer
                if (!transferred)
                {
                    message =
                        "Unable to transfer primary membership. " +
                        "The selected member may be inactive, " +
                        "ineligible or unavailable. Please refresh " +
                        "the page and try again.";

                    return false;
                }

                // Successful transfer
                message =
                    "Primary membership transferred successfully. " +
                    "You are now a regular school member.";

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to transfer " +
                    "primary membership.";

                return false;
            }
            catch (ArgumentException)
            {
                message =
                    "Invalid school or member information.";

                return false;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "Primary membership transfer SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to confirm the membership transfer. " +
                    "Please refresh the page and check the current " +
                    "primary representative.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Primary membership transfer error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. " +
                    "Please refresh the page and check the " +
                    "current primary representative.";

                return false;
            }
        }
        // =====================================================
        // GET ALL AUTHORIZED SCHOOLS OF LOGGED-IN USER
        // =====================================================

        public bool TryGetMySchools(
            out DataTable schools,
            out string message)
        {
            // Initialize output values
            schools = null;
            message = string.Empty;

            try
            {
                // Verify authenticated session
                if (!SessionHelper.IsLoggedIn())
                {
                    message =
                        "Your session has expired. Please log in again.";

                    return false;
                }

                // Verify School Representative role
                if (!SessionHelper.HasRole(
                    "School Representative"))
                {
                    message =
                        "You are not authorized to access school information.";

                    return false;
                }

                // Retrieve authenticated user ID
                int currentUserId =
                    SessionHelper.GetUserID();

                // Validate user session
                if (currentUserId <= 0)
                {
                    message =
                        "Invalid user session. Please log in again.";

                    return false;
                }

                // Retrieve authorized schools through DAL
                DataTable result =
                    schoolDAL.GetMySchools(currentUserId);

                // Validate database response
                if (result == null)
                {
                    message =
                        "Unable to retrieve school information.";

                    return false;
                }

                // Handle users without school memberships
                if (result.Rows.Count == 0)
                {
                    schools = result;

                    message =
                        "No active school memberships found.";

                    return true;
                }

                // Verify returned membership information
                foreach (DataRow row in result.Rows)
                {
                    // Validate required membership fields
                    if (row.IsNull("SchoolID") ||
                        row.IsNull("UserID") ||
                        row.IsNull("SchoolMemberID") ||
                        row.IsNull("IsActive"))
                    {
                        message =
                            "Invalid school membership information.";

                        return false;
                    }

                    int schoolId =
                        Convert.ToInt32(
                            row["SchoolID"]);

                    int memberUserId =
                        Convert.ToInt32(
                            row["UserID"]);

                    int schoolMemberId =
                        Convert.ToInt32(
                            row["SchoolMemberID"]);

                    bool isActive =
                        Convert.ToBoolean(
                            row["IsActive"]);

                    // Validate school and membership identifiers
                    if (schoolId <= 0 ||
                        schoolMemberId <= 0)
                    {
                        message =
                            "Invalid school information received.";

                        return false;
                    }

                    // Prevent unauthorized school data access
                    if (memberUserId != currentUserId)
                    {
                        message =
                            "Unauthorized school membership detected.";

                        return false;
                    }

                    // Verify active membership
                    if (!isActive)
                    {
                        message =
                            "Inactive school membership detected.";

                        return false;
                    }
                }

                // Return verified school records
                schools = result;

                message = string.Empty;

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message =
                    "You are not authorized to view these schools.";

                return false;
            }
            catch (ArgumentException)
            {
                message =
                    "Invalid school or user information.";

                return false;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "GetMySchools SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to retrieve your schools. " +
                    "Please try again.";

                return false;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "GetMySchools error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred while loading " +
                    "your schools. Please try again.";

                return false;
            }
        }
        // Validate mandatory fields
        private static string Required(
            string value,
            string fieldName,
            int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    fieldName + " is required.");
            }

            return Optional(
                value,
                fieldName,
                maxLength);
        }
        // Retrieve school profile for the logged-in representative
        public bool TryGetSchoolProfile(
            int schoolId,
            out SchoolModel school,
            out SchoolMemberModel member,
            out string representativeName,
            out string message)
        {
            school = null;
            member = null;
            representativeName = null;
            message = string.Empty;

            // Check authenticated session
            if (!SessionHelper.IsLoggedIn())
            {
                message = "Please login to access your school profile.";
                return false;
            }

            // Verify School Representative role
            if (!SessionHelper.HasRole("School Representative"))
            {
                message = "You are not authorized to access this profile.";
                return false;
            }

            // Retrieve user ID from session
            int userId = SessionHelper.GetUserID();

            if (userId <= 0)
            {
                message = "Your session has expired.";
                return false;
            }

            // Validate school ID
            if (schoolId <= 0)
            {
                message = "Invalid school selection.";
                return false;
            }

            try
            {
                // Retrieve authorized school details
                school = schoolDAL.GetSchoolProfile(
                    schoolId,
                    userId,
                    out member,
                    out representativeName);

                // Check school and membership
                if (school == null ||
                    member == null ||
                    !member.IsActive ||
                    member.UserID != userId ||
                    member.SchoolID != schoolId ||
                    school.SchoolID != schoolId)
                {
                    school = null;
                    member = null;
                    representativeName = null;

                    message =
                        "School profile not found or access denied.";

                    return false;
                }

                return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError(
                    "School profile SQL error: {0}",
                    ex.Number);

                message =
                    "Unable to retrieve school details. Please try again.";
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "School profile error: {0}",
                    ex.GetType().Name);

                message =
                    "An unexpected error occurred. Please try again.";
            }

            school = null;
            member = null;
            representativeName = null;

            return false;
        }

        // Use the authenticated session, never a representative ID supplied by the browser.
        public bool TryGetSchoolCorrectionRequest(
            int schoolId, out DataRow request, out string message)
        {
            request = null;
            message = string.Empty;
            try
            {
                if (schoolId <= 0 || !SessionHelper.IsLoggedIn() ||
                    !SessionHelper.HasRole("School Representative"))
                {
                    message = "This correction request is unavailable.";
                    return false;
                }

                int userId = SessionHelper.GetUserID();
                if (userId > 0)
                    request = schoolDAL.GetSchoolCorrectionRequest(schoolId, userId);

                if (request == null)
                {
                    message = "This correction request is unavailable.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError("School correction lookup SQL error: {0}", ex.Number);
            }
            catch (Exception ex)
            {
                Trace.TraceError("School correction lookup error: {0}", ex.GetType().Name);
            }
            message = "Unable to load reviewer remarks. Please try again.";
            return false;
        }

        public bool TryGetSchoolApprovalQueue(out DataTable schools, out string message)
        {
            schools = null;
            message = string.Empty;

            try
            {
                if (!SessionHelper.IsLoggedIn())
                {
                    message = "Please log in to review schools.";
                    return false;
                }

                int reviewerUserId = SessionHelper.GetUserID();
                if (reviewerUserId <= 0 ||
                    (!SessionHelper.HasRole("Administrator") && !SessionHelper.HasRole("Verifier")))
                {
                    message = "You are not authorized to review schools.";
                    return false;
                }

                schools = schoolDAL.GetSchoolApprovalQueue(reviewerUserId);
                if (schools != null)
                    return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError("School approval queue SQL error: {0}", ex.Number);
            }
            catch (Exception ex)
            {
                Trace.TraceError("School approval queue error: {0}", ex.GetType().Name);
            }

            message = "Unable to load school registrations. Please try again later.";
            return false;
        }

        // Approval timeline for an authorized representative or reviewer.
        // The DAL checks active membership and roles against the database.
        public bool TryGetSchoolApprovalHistory(
            int schoolId,
            out DataTable history,
            out string message)
        {
            history = null;
            message = string.Empty;
            const string unavailable = "School history is unavailable or access was denied.";

            try
            {
                if (!SessionHelper.IsLoggedIn())
                {
                    message = "Please sign in to view school approval history.";
                    return false;
                }

                int userId = SessionHelper.GetUserID();
                if (userId <= 0)
                {
                    message = "Your session has expired. Please sign in again.";
                    return false;
                }

                if (schoolId <= 0)
                {
                    message = "Invalid school selection.";
                    return false;
                }

                bool representative = SessionHelper.HasRole("School Representative");
                bool reviewer = SessionHelper.HasRole("Verifier") ||
                                SessionHelper.HasRole("Administrator");
                if (!representative && !reviewer)
                {
                    message = unavailable;
                    return false;
                }

                DataTable events = schoolDAL.GetSchoolApprovalHistory(schoolId, userId);
                // An authorized school always has at least its registration event.
                if (events == null || events.Rows.Count == 0)
                {
                    message = unavailable;
                    return false;
                }

                // Require the database access mode to agree with the signed-in role.
                foreach (DataRow row in events.Rows)
                {
                    string mode = Convert.ToString(row["AccessMode"]);
                    bool permitted = (representative && mode == "Representative") ||
                                     (reviewer && mode == "Reviewer");
                    if (!permitted || row.IsNull("SchoolID") ||
                        Convert.ToInt32(row["SchoolID"]) != schoolId)
                    {
                        message = unavailable;
                        return false;
                    }
                }

                history = events;
                return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError("School approval history SQL error {0} at line {1}.",
                    ex.Number, ex.LineNumber);
            }
            catch (Exception ex)
            {
                Trace.TraceError("School approval history lookup failed: {0}",
                    ex.GetType().Name);
            }

            message = "Unable to load school approval history. Please try again later.";
            return false;
        }

        public bool TryGetSchoolApprovalDetails(
            int schoolId, out DataRow school, out string message)
        {
            school = null;
            message = string.Empty;

            try
            {
                if (!SessionHelper.IsLoggedIn())
                {
                    message = "Please log in to review schools.";
                    return false;
                }

                int reviewerUserId = SessionHelper.GetUserID();
                if (reviewerUserId <= 0 ||
                    (!SessionHelper.HasRole("Administrator") && !SessionHelper.HasRole("Verifier")))
                {
                    message = "You are not authorized to review schools.";
                    return false;
                }

                if (schoolId <= 0)
                {
                    message = "Invalid school ID.";
                    return false;
                }

                school = schoolDAL.GetSchoolApprovalDetails(schoolId, reviewerUserId);
                if (school == null)
                {
                    message = "School not found or access denied.";
                    return false;
                }

                return true;
            }
            catch (SqlException ex)
            {
                Trace.TraceError("School approval details SQL error: {0}", ex.Number);
            }
            catch (Exception ex)
            {
                Trace.TraceError("School approval details error: {0}", ex.GetType().Name);
            }

            message = "Unable to load school details. Please try again later.";
            return false;
        }

        public bool TryReviewSchoolRegistration(
            int schoolId, string decision, string remarks,
            byte[] expectedRowVersion, out string message)
        {
            try
            {
                if (!SessionHelper.IsLoggedIn())
                {
                    message = "Please log in again.";
                    return false;
                }

                int reviewerUserId = SessionHelper.GetUserID();
                if (reviewerUserId <= 0 ||
                    (!SessionHelper.HasRole("Administrator") &&
                     !SessionHelper.HasRole("Verifier")))
                {
                    message = "You are not authorized to review schools.";
                    return false;
                }

                if (schoolId <= 0)
                {
                    message = "Invalid school ID.";
                    return false;
                }

                if (expectedRowVersion == null || expectedRowVersion.Length != 8)
                {
                    message = "Please reload the school details before reviewing.";
                    return false;
                }

                decision = (decision ?? string.Empty).Trim();
                remarks = (remarks ?? string.Empty).Trim();

                if (remarks.Length > 500)
                {
                    message = "Review remarks cannot exceed 500 characters.";
                    return false;
                }

                string successMessage;
                switch (decision)
                {
                    case "Approved":
                        successMessage = "School registration approved.";
                        break;

                    case "Rejected":
                        if (remarks.Length == 0)
                        {
                            message = "Please enter a reason for rejection.";
                            return false;
                        }
                        successMessage = "School registration rejected.";
                        break;

                    case "ChangesRequested":
                        if (remarks.Length == 0)
                        {
                            message = "Please specify the required changes.";
                            return false;
                        }
                        successMessage = "Changes requested successfully.";
                        break;

                    default:
                        message = "Invalid review decision.";
                        return false;
                }

                bool saved = schoolDAL.ReviewSchoolRegistration(
                    schoolId, reviewerUserId, decision, remarks, expectedRowVersion);

                if (!saved)
                {
                    message = "Review not saved. The record or your access may have changed. Please refresh.";
                    return false;
                }

                message = successMessage;
                return true;
            }
            catch (SqlException ex)
            {
                string reference = Guid.NewGuid().ToString("N").Substring(0, 12);
                foreach (SqlError error in ex.Errors)
                {
                    Trace.TraceError(
                        "School review {0}: school={1}, SQL={2}, state={3}, line={4}, procedure={5}",
                        reference, schoolId, error.Number, error.State, error.LineNumber, error.Procedure);
#if DEBUG
                    Debug.WriteLine("School review " + reference + " SQL " +
                        error.Number + " at line " + error.LineNumber + ": " + error.Message);
#endif
                }

                message = ex.Number == 1205
                    ? "Review rolled back. Reopen the school from the queue before retrying."
                    : "Could not confirm the review. Check the current status before retrying.";
                message += " Reference " + reference + ".";
#if DEBUG
                if (System.Web.HttpContext.Current != null &&
                    System.Web.HttpContext.Current.Request.IsLocal)
                {
                    message += " SQL " + ex.Number + ", line " + ex.LineNumber + ".";
                }
#endif
                return false;
            }
            catch (Exception ex)
            {
                string reference = Guid.NewGuid().ToString("N").Substring(0, 12);
                Trace.TraceError("School review {0}: school={1}, exception={2}",
                    reference, schoolId, ex.GetType().FullName);
#if DEBUG
                Debug.WriteLine("School review " + reference + ": " + ex.ToString());
#endif
                message = "Could not confirm the review. Check the current status before retrying. Reference "
                    + reference + ".";
                return false;
            }
        }

        // Validate optional fields
        private static string Optional(
            string value,
            string fieldName,
            int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();

            if (value.Length > maxLength)
            {
                throw new ArgumentException(
                    fieldName + " cannot exceed " +
                    maxLength + " characters.");
            }

            return value;
        }
    }
}