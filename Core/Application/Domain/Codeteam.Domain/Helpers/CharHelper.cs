using Codeteam.Domain.Entities;

namespace Codeteam.Domain.Helpers
{
    internal static class CharHelper
    {
        internal static bool OnlyNumber(this string str)
        {
            if (string.IsNullOrEmpty(str)) return false;
            foreach (var ch in str)
            {
                if (!char.IsNumber(ch))
                    return false;
            }
            return true;
        }
    }
}
