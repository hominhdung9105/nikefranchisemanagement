namespace Franchise.Domain.Enums
{
    public enum ApplicationStatus : byte
    {
        // Dev 1: Consultant flow
        Submitted = 1,
        Assigned = 2,
        AppointmentScheduled = 3,
        SurveySubmitted = 4,
        SurveyApproved = 5,
        SurveyRejected = 6,
        PackageSelected = 7,

        // Dev 2: Admin flow
        ContractDrafting = 8,
        Contracted = 9,

        // Terminal states
        Withdrawn = 10
    }
}
