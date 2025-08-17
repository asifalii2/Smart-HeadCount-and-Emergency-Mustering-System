namespace FypProject.Models
{
    public class ActionResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public string code { get; set; }
    }

    public class ActionResponseList<T>
    {
        public string status { get; set; }
        public string message { get; set; }
        public string code { get; set; }
        public List<T> list { get; set; }
    }
}
