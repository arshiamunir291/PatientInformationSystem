using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace PatientInformationSystem.Models
{
    public class AddPatient
    {

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }= null!;

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }= null!;

        [JsonPropertyName("email")]
        public string Email { get; set; }= null!;

        [JsonPropertyName("gender")]
        public string Gender { get; set; }= null!;

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }= null!;

        [JsonPropertyName("city")]
        public string City{ get; set; }= null!;

        [JsonPropertyName("dateOfBirth")]
        public string DateOfBirth { get; set; }= null!;
    }
}
