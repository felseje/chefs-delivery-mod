namespace ChefsDelivery.Helpers;

using System.Globalization;
using System.Text;

public static class NamingHelper
{
    public static string ToSnakeCase(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }

        var sb = new StringBuilder();

        sb.Append(char.ToLower(key[0], CultureInfo.InvariantCulture));

        for (int i = 1; i < key.Length; i++)
        {
            char current = key[i];

            if (char.IsUpper(current))
            {
                char previous = key[i - 1];

                if (char.IsLower(previous) || (i + 1 < key.Length && char.IsLower(key[i + 1])))
                {
                    sb.Append('_');
                }
            }

            sb.Append(char.ToLower(current, CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }
}
