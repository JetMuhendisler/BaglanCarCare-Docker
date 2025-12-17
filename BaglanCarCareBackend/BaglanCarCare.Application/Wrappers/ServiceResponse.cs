namespace BaglanCarCare.Application.Wrappers
{
    // API cevaplarını standartlaştırır (Data, Success, Message).
    public class ServiceResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public ServiceResponse(T data) { Data = data; Success = true; Message = "Başarılı"; }
        public ServiceResponse(string message, bool success) { Success = success; Message = message; }
    }
}