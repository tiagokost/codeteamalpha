using System.Text.RegularExpressions;

namespace Codeteam.Domain.Validation
{
    public static class RegexValidation
    {
        public static bool ContainsSpecialChar(string value)
        {
            var regexItem = new Regex("[^a-zA-Z0-9 ]");

            if (regexItem.IsMatch(value)) return true;
            return false;
        }
    }
}
