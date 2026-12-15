namespace Advent2026.Day04;

public class Solution
{
    public List<BarCode> barCodes;

    public Solution(string input)
    {
        var lines = Input.GetInputLines(input).ToArray();

        var inputParser = new InputParser<BarCode>("line");

        barCodes = inputParser.Parse(lines);
    }
    public Solution() : this("Input.txt") { }

    public class BarCode
    {
        public string RawCode { get; set; }

        [ComplexParserTarget("code")]
        public BarCode(string rawCode)
        {
            RawCode = rawCode;
        }

        public int GetShortestPatternLength()
        {
            for (int n = 1; n <= RawCode.Length; n++)
            {
                var pattern = Enumerable.Repeat('?', n).ToArray();

                if (CheckAndSetPattern(pattern, n)) return n;
            }

            throw new NotImplementedException($"no pattern exists for {RawCode}");
        }

        public bool CheckAndSetPattern(char[] pattern, int n)
        {
            for (int i = 0; i < RawCode.Length; i++)
            {
                var codeChar = RawCode[i];
                var patternChar = pattern[i % pattern.Length];

                if (codeChar == '?')
                    continue;

                if (patternChar == '?')
                {
                    pattern[i % pattern.Length] = codeChar;
                    patternChar = codeChar;
                }

                if (codeChar != patternChar)
                    return false;
            }

            return true;
        }
    }

    public object GetResult1()
    {
        return barCodes.Sum(bc => bc.GetShortestPatternLength());
    }

    public object GetResult2()
    {
        var longBarCode = barCodes.Aggregate((bc1, bc2) => new BarCode(bc1.RawCode + bc2.RawCode));

        return longBarCode.GetShortestPatternLength();
    }
}
