using Zxcvbn;

namespace Services
{
    public class StrongPasswordService: IStrongPasswordService
    {
        public Result GetStrongPassword(string password)
        {
            // zxcvbn throws on an empty password; an empty result has the lowest score (0).
            if (string.IsNullOrEmpty(password))
                return new Result();

            return Zxcvbn.Core.EvaluatePassword(password);
        }

    }
}
