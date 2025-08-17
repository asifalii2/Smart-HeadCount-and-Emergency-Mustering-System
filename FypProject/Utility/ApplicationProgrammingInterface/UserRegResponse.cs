namespace FypProject.Utility.ApplicationProgrammingInterface
{
    public class UserRegResponse
    {
        public int statusCode { get; set; }
        public string message { get; set; }
        public object data { get; set; }
        public object permissions { get; set; }
    }
}
