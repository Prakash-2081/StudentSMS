namespace Application.Services.Common
{
   public class ApiResponse
   {
        public string Message { get; set; }
        public string Error { get; set; }
        public Status Status { get; set; }
    }
    public class ApiResponse<T> : ApiResponse
    {
        public List<T> Data { get; set; }
    }
}
