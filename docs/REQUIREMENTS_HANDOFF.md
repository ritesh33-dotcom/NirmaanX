# NirmaanX — Developer 3 infrastructure requirements
Status: source draft prepared against master/feature/requirements baseline commit 45f9763075dc79e853dc10e552d3fb8171c60f81. The developer reported a successful Windows rebuild, creation of all 21 tables, local homepage/login, and successful display of the updated requirements UI; full acceptance tests are still pending. Source is on the personal fork feature/requirements branch. Project registration and the conservative school access policy were approved by the user on 2026-12-26; Windows/SQL testing remains pending.

## Scope
- Facility assessments: create and list per approved school.
- Active requirement-category lookup.
- Create, edit, list and open drafts; transactional Draft -> Submitted with timestamp and exactly one status history row.
- Evidence upload (JPEG/PNG/PDF, maximum 2 MiB, extension/MIME/signature checks, generated storage keys, App_Data storage, authenticated attachment downloads).
- Read-only tracking and status history for all downstream states; no downstream transitions.

No schema edits. Existing scripts 07–11 are authoritative. Draft creation is an initial state, not a status transition: history cannot represent null or equal old/new statuses. The first history entry is the actual Draft -> Submitted transition.
Facility assessments are associated with SchoolID, not RequirementID. No unsupported joins/columns were added.

## Approved module access policy (2026-12-26)
- Active School Representative in an approved school with active SchoolMembers membership can read; only active primary member can write. Access is rechecked in SQL for every operation with user/role active checks.
- Draft is editable; Submitted and all later states are read-only in this module. Primary representative can manage the school's draft, including a prior primary member's draft. The active primary representative manages the school's draft; confirm any future changes with the team lead.
- Evidence may be uploaded to Draft only; school members may download authorized records. Verifier evidence access and downstream status changes are Friend 3's separately agreed handoff.
- Upload cap 2 MiB fits default request limits in principle, but deployment limits must be confirmed. Signature checks are not malware scanning. Do not expose App_Data directly; grant application identity only required folder permissions. For deployment, provide malware scanning/quotas and orphan-file reconciliation, secure storage and backups. If a SQL commit result is uncertain, preserve file and reconcile rather than delete possibly committed evidence.
- Existing login must actually create session with SessionHelper.SetUserSession. Baseline Login.aspx.cs verifies passwords but does not set session. Harsh owns fixing it. Base class also requires session-bound ViewState and individual guarded handlers. Review shared session rotation/CSRF policy before release.
- Notify/audit integration shared services remain pending Harsh's agreed API.

## Install (friend's Visual Studio)
1. Confirm branch: git checkout feature/requirements; git pull --ff-only <fork-remote> feature/requirements
2. Pull the fork's feature/requirements branch; the module files are already added. Do not overwrite another module.
3. The classic .NET Framework 4.8 project now registers all module .cs and .aspx files. Review the added ItemGroup in NirmaanX.Web.csproj.
4. Ensure NirmaanXConnection points to the local database with existing 21 scripts and default categories executed. Do not commit machine-specific Web.config or credentials.
5. Ensure authentication and approved synthetic school with active primary School Representative are available.
6. Rebuild in Windows Visual Studio. Open /Pages/Requirements/MyRequirements.aspx and /Pages/Requirements/FacilityAssessment.aspx after login. Navigation links between these pages are local; shared Site.Master navigation not edited.
7. Run local acceptance checks before PR: anonymous and wrong-role deny; cross-school access deny; inactive member deny; pending school deny; primary approved-school assessment saves and lists; invalid condition and overlong values reject; draft create/edit persists; inactive category rejects; stale RowVersion edit/submit rejects; successful submit changes status/timestamp and exactly one history entry; repeat submit rejects; approved non-primary can read but not write under approved policy; safe evidence upload/download works; oversized, wrong signature, unauthorized evidence ID reject; submitted evidence upload rejects.
8. Inspect git diff: only module-owned files, approved project-file registration and agreed handoff documentation. Commit small feature increment, push to feature/requirements and open PR for Harsh. Never directly merge master.

## Regression and handoff status
Files created: Models/InfrastructureModels.cs, DAL/InfrastructureRequirementsDAL.cs, BLL/InfrastructureRequirementsBLL.cs, Pages/Requirements/RequirementModulePage.cs, FacilityAssessment.aspx/.cs/.designer.cs, MyRequirements.aspx/.cs/.designer.cs, RequirementDetails.aspx/.cs/.designer.cs, this handoff and proposed project entries. Existing files modified in registration commit: NirmaanX.Web.csproj and module handoff/approval notes. Database DDL changes: none. Build/test: initial Windows build and local login reported successful; full workflow tests remain pending. Remote commit: see Git history on the personal fork. No upstream PR or merge performed.


## School dropdown authorization regression
The authorization SQL uses a distinct inner school alias (`authSchool`), so the school dropdown's outer `s.SchoolID` remains correctly correlated. Test with two synthetic approved schools and one active primary representative assigned to only one of them: only the assigned school should appear in both dropdowns. Direct access to the other school, its requirements and evidence must be denied. This correction was source-reviewed; rerun the Windows tests before merging.
