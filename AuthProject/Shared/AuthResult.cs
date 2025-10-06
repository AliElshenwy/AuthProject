namespace AuthProject.Shared
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public IEnumerable<string>? Errors { get; set; }
        public string? Token { get; set; }

        public AuthResult()
        {
            
        }
        public AuthResult(bool success, string messageOrToken)
        {
            Success = success;
            Errors = success ? Array.Empty<string>() : new[] { messageOrToken };
            Token = success ? messageOrToken : null;
        }

        public AuthResult(bool success, IEnumerable<string> errors)
        {
            Success = success;
            Errors = errors;
            Token = null;
        }


    }
}
