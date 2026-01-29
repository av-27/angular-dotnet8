namespace Models
{
    public class ResponseModel<TEntity>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } 

        public TEntity Data { get; set; }    
    }

    public class ErrorModel
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

}
