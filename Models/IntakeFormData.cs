namespace GovAuto.Models
{
    public class IntakeFormData
    {
        public PersonalInfo PersonalInfo { get; set; } = new();
        public MaritalFamilyInfo MaritalFamilyInfo { get; set; } = new();
        public EmploymentInfo EmploymentInfo { get; set; } = new();
        public MedicalConditions MedicalConditions { get; set; } = new();
        public List<DoctorInfo> Doctors { get; set; } = new();
        public List<MedicalTestInfo> Tests { get; set; } = new();
        public List<MedicationInfo> Medications { get; set; } = new();
        public WorkHistory WorkHistory { get; set; } = new();
        public EducationMilitaryInfo EducationMilitaryInfo { get; set; } = new();
    }

    // ===========================================================
    // SECTION 1: Personal Information
    // ===========================================================
    public class PersonalInfo
    {
        public string? FullName { get; set; }
        public string? SocialSecurityNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Age { get; set; }
        public DateTime? AllegedOnsetDate { get; set; }
        public string? Phone { get; set; }
        public string? Cellular { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public bool? BlindOrLowVision { get; set; }
        public bool? UnableToWork12Months { get; set; }
        public bool? AppliedForSSD { get; set; }
        public bool? DeniedInLast60Days { get; set; }
        public string? PreferredLanguage { get; set; }
        public bool? IsUSCitizen { get; set; }
        public DateTime? CitizenshipDate { get; set; }
        public string? PlaceOfBirthCity { get; set; }
        public string? PlaceOfBirthState { get; set; }
        public string? MothersMaidenName { get; set; }
    }

    // ===========================================================
    // SECTION 2: Marital & Family
    // ===========================================================
    public class MaritalFamilyInfo
    {
        public bool? IsCurrentlyMarried { get; set; }
        public SpouseInfo? CurrentSpouse { get; set; }
        public List<SpouseInfo> PriorMarriages { get; set; } = new();
        public List<ChildInfo> Children { get; set; } = new();
        public bool? HasOtherSSNs { get; set; }
        public List<string> OtherSSNs { get; set; } = new();
        public bool? HasOtherNames { get; set; }
        public List<string> OtherNames { get; set; } = new();
    }

    public class SpouseInfo
    {
        public string? Name { get; set; }
        public string? SSN { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? DateOfMarriage { get; set; }
        public string? PlaceOfMarriageCity { get; set; }
        public string? PlaceOfMarriageState { get; set; }
        public DateTime? DateOfDivorce { get; set; }
        public string? PlaceOfDivorceCity { get; set; }
        public string? PlaceOfDivorceState { get; set; }
    }

    public class ChildInfo
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public bool? StillInHighSchool { get; set; }
    }

    // ===========================================================
    // SECTION 3: Employment & Income
    // ===========================================================
    public class EmploymentInfo
    {
        public bool? Worked2024 { get; set; }
        public bool? Worked2025 { get; set; }
        public decimal? TotalEarnings2024 { get; set; }
        public decimal? TotalEarnings2025 { get; set; }
        public bool? SelfEmployed2024 { get; set; }
        public bool? SelfEmployed2025 { get; set; }
        public string? BusinessType2024 { get; set; }
        public string? BusinessType2025 { get; set; }
        public List<EmployerInfo> Employers { get; set; } = new();
        public bool? WorkedOutsideUS { get; set; }
        public bool? ForeignBenefits { get; set; }
        public bool? NonCoveredWork { get; set; }
        public bool? ReceivingPension { get; set; }
    }

    public class EmployerInfo
    {
        public string? EmployerName { get; set; }
        public string? Address { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    // ===========================================================
    // SECTION 4: Medical Conditions
    // ===========================================================
    public class MedicalConditions
    {
        public List<string> Conditions { get; set; } = new();
        public string? Weight { get; set; }
        public string? Height { get; set; }
        public List<ContactPerson> EmergencyContacts { get; set; } = new();
        public bool? SeenDoctorPhysical { get; set; }
        public bool? SeenDoctorMental { get; set; }
    }

    public class ContactPerson
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Relationship { get; set; }
    }

    // ===========================================================
    // SECTION 5: Doctors / Clinics
    // ===========================================================
    public class DoctorInfo
    {
        public string? Name { get; set; }
        public string? ClinicName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime? InitialVisit { get; set; }
        public DateTime? LastVisit { get; set; }
        public DateTime? NextVisit { get; set; }
        public string? ConditionsTreated { get; set; }
    }

    // ===========================================================
    // SECTION 6: Tests
    // ===========================================================
    public class MedicalTestInfo
    {
        public string? KindOfTest { get; set; }
        public DateTime? DateOfTest { get; set; }
        public string? OrderedBy { get; set; }
    }

    // ===========================================================
    // SECTION 7: Medications
    // ===========================================================
    public class MedicationInfo
    {
        public string? Name { get; set; }
        public string? PrescribedBy { get; set; }
        public string? Reason { get; set; }
        public string? SideEffects { get; set; }
    }

    // ===========================================================
    // SECTION 8: Work History
    // ===========================================================
    public class WorkHistory
    {
        public int? NumberOfJobsPast5Years { get; set; }
        public List<JobHistoryInfo> JobList { get; set; } = new();
    }

    public class JobHistoryInfo
    {
        public string? JobTitle { get; set; }
        public string? BusinessType { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public double? HoursPerDay { get; set; }
        public int? DaysPerWeek { get; set; }
        public string? RateOfPay { get; set; }
        public string? DutiesDescription { get; set; }
        public string? HeaviestWeightLifted { get; set; }
        public string? FrequentWeightLifted { get; set; }
        public string? ConditionsAffectingWork { get; set; }
    }

    // ===========================================================
    // SECTION 9: Education & Military
    // ===========================================================
    public class EducationMilitaryInfo
    {
        public bool? CanReadWrite { get; set; }
        public bool? SpecialEducation { get; set; }
        public string? HighestEducationCompleted { get; set; }
        public DateTime? LastDateAttended { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolCity { get; set; }
        public string? SchoolState { get; set; }
        public bool? ServedInMilitary { get; set; }
        public string? MilitaryBranch { get; set; }
        public string? Rank { get; set; }
    }
}
