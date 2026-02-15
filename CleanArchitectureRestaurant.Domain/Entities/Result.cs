namespace CleanArchitectureRestaurant.Domain.Entities;

public class Result<T>
{
    public bool IsSucces { get; set; }
    public T Value { get; set; }
    public string Error { get; set; }

    public enum Codes
    {
        Created = 201,
        Updated = 204,
        Deleted = 204,
        NotFound = 404
    }
    public Codes Code { get; set; }

    public Result(bool succes, T value, string error, Codes statusCode)
    {
        this.IsSucces = succes;
        this.Value = value;
        this.Error = error;
        this.Code = statusCode;
    }

    public static Result<T> Success(T value) => new(true, value, null, default);
    public static Result<T> Success(T value, Codes statusCode) => new(true, value, null, statusCode);
    public static Result<T> Failure(string error) => new(false, default, error, default);
    public static Result<T> Failure(string error, Codes statuscode) => new(false, default, error, statuscode);
}