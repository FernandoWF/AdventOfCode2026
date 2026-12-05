namespace Solutions.Day05;

internal interface IButton
{
    string Transform(string number);
}

internal class ConcatenationButton(string value) : IButton
{
    public string Transform(string number) => number is "0" ? value : number + value;
}

internal class MultiplicationButton(string multiplier) : IButton
{
    private readonly int multiplier = int.Parse(multiplier);

    public string Transform(string number) => (int.Parse(number) * multiplier).ToString();
}

internal class DivisionButton(string divisor) : IButton
{
    private readonly int divisor = int.Parse(divisor);

    public string Transform(string number) => (int.Parse(number) / divisor).ToString();
}

internal class ReplacementButton(char sourceDigit, char targetDigit) : IButton
{
    public string Transform(string number) => number.Replace(sourceDigit, targetDigit);
}

internal class OctalConversionButton : IButton
{
    public string Transform(string number) => Convert.ToString(int.Parse(number), toBase: 8);
}

internal class TrimButton : IButton
{
    public string Transform(string number) => number.Length == 1 ? "0" : number[..^1];
}
