using System.Text.Json;

namespace StudentManagementSystemZest.DTOs
{
    public class ErrorDetails
    {
        // Will hold the HTTP status code (e.g. 500)
        public int StatusCode { get; set; }        
        //  hold the actual error message
        public string? Message { get; set; }

        /// A handy helper method. When we call this, it automatically converts 
        /// our C# object into a JSON string to send over the internet.
        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
