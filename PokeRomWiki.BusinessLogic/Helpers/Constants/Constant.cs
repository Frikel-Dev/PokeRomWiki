namespace PokeRomWiki.BusinessLogic.Helpers.Constants
{
    public enum ResponseCode
    {
        Ok = 200,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        InternalServerError = 500
    }

    public static class Code
    {
        public const string Success = "Success";
        public const string Error = "Error";
        public const string ValidationError = "ValidationError";
        public const string NotFound = "NotFound";
    }
}
