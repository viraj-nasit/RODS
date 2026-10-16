using AutoMapper;

namespace TSB.RODS.Data.Utilities
{
    public sealed class UpperUnderscoreToPascalNamingConvention : INamingConvention
    {

        public static readonly UpperUnderscoreToPascalNamingConvention Instance = new();
        public string SeparatorCharacter => "_";
        public string[] Split(string input)
        {
            List<string> result = null;
            int lower = 0;
            for (int index = 1; index <= input.Length; index++)
            {
                if (input[lower] == '_')
                {
                    lower++;
                    continue;
                }
                else if (result == null || input[lower - 1] == '_')
                {
                    result ??= new();
                    result.Add(input[lower..index]);
                }
                else
                {
                    result.Add(input[lower..index].ToLowerInvariant());
                }
                lower++;
            }
            if (result == null)
            {
                return Array.Empty<string>();
            }
            return result.ToArray();
        }
    }
}
