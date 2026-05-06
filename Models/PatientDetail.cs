namespace PatientInformationSystem.Models
{
    public class PatientDetail
    {
        public int PatientId { get; set; }
        public string FullName { get; set; }= null!;
        public string Email { get; set; }= null!;
        public string City{ get; set; }= null!;
        public string PhoneNumber { get; set; }= null!;
        public DateOnly DateOfBirth { get; set; }
    }
}
