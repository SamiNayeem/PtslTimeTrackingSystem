
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MudBlazor;
using System.ComponentModel;
using System.Text.Json;

namespace PtslTimeTrackingSystem.Models
{
    public class Employee
    {
        public string PtslId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }
        public int TeamId { get; set; }
        public string Gender { get; set; }
        public int OfficeId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string ImageBase64 { get; set; }
    }



    public class ModifyEmployeeRequest
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Designation is required")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        public string Address { get; set; }

        [Required(ErrorMessage = "Office is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select an office")]
        public int OfficeId { get; set; }

        public DateTime? JoiningDate { get; set; }

        [Required(ErrorMessage = "Team is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a team")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        public bool IsActive { get; set; }
    }



    public class Int32JsonConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                if (int.TryParse(reader.GetString(), out int value))
                {
                    return value;
                }
            }
            else if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetInt32();
            }

            throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }

    public class NullableInt32JsonConverter : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                if (int.TryParse(reader.GetString(), out int value))
                {
                    return value;
                }
            }
            else if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetInt32();
            }

            throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteNumberValue(value.Value);
            }
        }
    }
}
