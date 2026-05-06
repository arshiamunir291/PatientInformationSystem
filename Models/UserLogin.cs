using System.Text.Json.Serialization;

namespace PatientInformationSystem.Models
{
    public class UserLogin
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;
    }
}
