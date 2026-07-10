using System.Text.Json.Serialization;

namespace MyCinemaAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        [JsonIgnore]
        public string Password { get; set; }
        [JsonIgnore]
        public string ConfirmPassword { get; set; }
        public string Role { get; set; } = "user"; //admin //moderator 
        public DateTime CreatedAt { get; set; } = DateTime.Now; //UtcNow
        public DateTime? LastLogin { get; set; }
        public bool isAsctive { get; set; } = true;
    }
}
