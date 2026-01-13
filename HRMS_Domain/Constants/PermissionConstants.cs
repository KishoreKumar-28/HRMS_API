using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public class PermissionConstants
    {
        public static class Holidays
        {
            public const string HolidayCreate = "holiday.create";
            public const string HolidayUpdate = "holiday.update";
            public const string HolidayView = "holiday.view";
            public const string HolidayDelete = "holiday.delete";
        }

        public static class Events
        {
            public const string EventCreate = "events.create";
            public const string EventUpdate = "events.update";
            public const string EventView = "events.view";
            public const string EventViewOwn = "events.view.own";
            public const string EventDelete = "events.delete";
        }

        public static class UserManagement
        {
            public const string UserCreate = "user.create";
            public const string UserUpdate = "user.update";
            public const string UserDelete = "user.delete";
            

            public const string UserViewAll = "user.view.all";
            public const string UserViewCompany = "user.view.company";
            public const string UserViewTeam = "user.view.team";
            public const string UserViewSelf = "user.view.self";
            public const string UserViewReportingHead = "user.view.reportinghead";
            public const string UserViewTeamAppraisal = "user.view.team.appraisal";

            public const string UserProfileCreate = "userprofile.create";
            public const string UserProfileCreateSelf = "userprofile.create.self";
            public const string UserProfileUpdate = "userprofile.update";
            public const string UserProfileUpdateSelf = "userprofile.update.self";
            public const string UserProfileDelete = "userprofile.delete";
            public const string UserProfileDeleteSelf = "userprofile.delete.self";
            public const string UserProfileViewAll = "userprofile.view.all";
            public const string UserProfileViewCompany = "userprofile.view.company";
            public const string UserProfileViewTeam = "userprofile.view.team";
            public const string UserProfileViewSelf = "userprofile.view.self";


        }

        public class KnowledgeBase
        {
            public const string KBMasterCreate = "knowledgebase.master.create";
            public const string KBMasterUpdate = "knowledgebase.master.update";
            public const string KBMasterViewCompany= "knowledgebase.master.view.company";
            public const string KBMasterView= "knowledgebase.master.view";

            public const string KBDataCreate = "knowledgebase.data.create";
            public const string KBDataUpdate = "knowledgebase.data.update";
            public const string KBDataViewCompany = "knowledgebase.data.view.company";
            public const string KBDataView = "knowledgebase.data.view";
        }

        public class Onboarding
        {
            public const string DocumentsManage = "onboarding.documents.manage";
            public const string DocumentsOwn = "onboarding.documents.manage.own";
            public const string DocumentsView = "onboarding.documents.view";           
        }

        public static class TalentAcquisition
        {
            public const string MRFCreate = "talent.mrf.create";// To add
            public const string MRFDelete = "talent.mrf.delete";
            public const string MRFView = "talent.mrf.view";
            public const string MRFViewSelf = "talent.mrf.view.self";
            public const string MRFViewApproved = "talent.mrf.view.approved"; // To add

            public const string MRFApprove = "talent.mrf.approve";
            public const string MRFReject = "talent.mrf.reject";
            public const string MRFHold = "talent.mrf.onhold";

            public const string MRFAssign = "talent.mrf.assign";
            public const string MRFReAssign = "talent.mrf.reassign";
            public const string Allocation = "talent.allocation"; // To add
            public const string AllocationSelf = "talent.allocation.self";// To add

            public const string MyCandidate = "talent.my.candidate"; // To Add
            public const string MRFCandidate = "talent.mrf.candidate";
            public const string CandidateCreate = "talent.candidate.create";// To Add
            public const string CandidateDelete = "talent.candidate.delete";// To Add
            public const string CandidateAction = "talent.candidate.action";
            public const string ScheduleInterview = "talent.schedule.interview";

            public const string PanelMasterManage = "talent.panelmaster.manage";
            public const string MRFPrefixManage = "talent.mrfprefix.manage";

        }

        public static class GlobalMasters
        {
            public const string MastersManage = "global.masters.manage";
        }
          

    }
}
