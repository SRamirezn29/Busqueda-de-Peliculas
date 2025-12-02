namespace examen1.Models
{
    public class AppResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public static AppResult Error(string message)
        {
            return new AppResult { IsValid = false, Message = message };
        }
        public static AppResult Success(string message, object data)
        {
            return new AppResult { IsValid = true, Message = message, Data = data };
        }
    }
}
