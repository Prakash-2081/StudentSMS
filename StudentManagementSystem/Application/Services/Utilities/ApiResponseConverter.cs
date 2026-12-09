using Application.Services.Common;

namespace Application.Services.Utilities
{
    public static class ApiResponseConverter
    {
        public static ApiResponse SetSuccess()
        {
            return new ApiResponse
            {
                Status = Status.Success,
                Message = Message.Success
            };
        }
        public static ApiResponse<T> SetSuccess<T>(List<T> data) where T: class
        {
            return new ApiResponse<T>
            {
                Data = data,
                Status = Status.Success,
                Message = Message.Success
            };
        }
        public static ApiResponse<T> SetSuccess<T>(T data) where T: class
        {
            return new ApiResponse<T>
            {
                Data = data is null ? [] : new List<T> { data},
                Status = Status.Success,
                Message = Message.Success
            };
        }
        public static ApiResponse SetSuccess(string message)
        {
            return new ApiResponse
            {
                Status = Status.Success,
                Message = message
            };
        }
        public static ApiResponse SetFailed(string error)
        {
            return new ApiResponse
            {
                Status = Status.Failed,
                Message = Message.Error,
                 Error = error
            };
        }
        public static ApiResponse<T> SetFailed<T>(string error) where T : class
        {
            return new ApiResponse<T>
            {
                Data = [],
                Error = error,
                Message = Message.Error,
                Status = Status.Failed
            };
        }
    }
}
