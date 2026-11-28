using GymManagment.Busniess.Enum;
  
namespace GymManagment.Busniess.ResultPattern
{
    public sealed record ResultPattern(bool Success,string? Error = null,ResultKind Result = ResultKind.Ok)
    {
        public static ResultPattern OK()  => new(true);

        public static ResultPattern Fail(string error)=> new(false, error, ResultKind.Conflict);

        public static ResultPattern NotFound(string error = "Not Found")=> new(false, error, ResultKind.NotFound);

        public static ResultPattern Validation(string error)=> new(false, error, ResultKind.ValidationFailed);
    }

    public sealed record ResultPattern<T>(bool Success,T? Value,string? Error = null,ResultKind Result = ResultKind.Ok)
    {
        public static ResultPattern<T> Ok(T value)
            => new(true, value);

        public static ResultPattern<T> Fail(string error)
            => new(false, default, error, ResultKind.Conflict);

        public static ResultPattern<T> NotFound(string error = "Not Found")
            => new(false, default, error, ResultKind.NotFound);
        public static ResultPattern<T> Validation(string error) => new(false,default,error, ResultKind.ValidationFailed);

    }
}