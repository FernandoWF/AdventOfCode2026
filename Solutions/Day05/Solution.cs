using System.Text.RegularExpressions;

namespace Solutions.Day05;

internal sealed partial class Solution : ISolution<Solution, int, int>
{
    [GeneratedRegex(@"\[(\d+)\]")]
    private static partial Regex ConcatenationButtonRegex { get; }

    [GeneratedRegex(@"\[\*(\d+)\]")]
    private static partial Regex MultiplicationButtonRegex { get; }

    [GeneratedRegex(@"\[/(\d+)\]")]
    private static partial Regex DivisionButtonRegex { get; }

    [GeneratedRegex(@"\[(\d)->(\d)\]")]
    private static partial Regex ReplacementButtonRegex { get; }

    private static IButton[] ParseButtons(Input input)
    {
        return input.Lines[0]
            .Split(' ')
            .Select<string, IButton>(text =>
            {
                var match = ConcatenationButtonRegex.Match(text);
                if (match.Success)
                {
                    return new ConcatenationButton(match.Groups[1].Value);
                }

                match = MultiplicationButtonRegex.Match(text);
                if (match.Success)
                {
                    return new MultiplicationButton(match.Groups[1].Value);
                }

                match = DivisionButtonRegex.Match(text);
                if (match.Success)
                {
                    return new DivisionButton(match.Groups[1].Value);
                }

                match = ReplacementButtonRegex.Match(text);
                if (match.Success)
                {
                    return new ReplacementButton(match.Groups[1].Value[0], match.Groups[2].Value[0]);
                }

                return text switch
                {
                    "[oct]" => new OctalConversionButton(),
                    "[bksp]" => new TrimButton(),
                    _ => throw new ArgumentException($"Input contains unexpected button: {text}", nameof(input))
                };
            })
            .ToArray();
    }

    public static int RunPart1(Input input)
    {
        var buttons = ParseButtons(input);

        Dictionary<(string, IButton), string> resultByNumberAndButton = [];

        CalculateReacheableNumbers(
            number: "0",
            currentButtonPresses: 0,
            maximumButtonPresses: 3,
            buttons,
            resultByNumberAndButton);

        return resultByNumberAndButton.Values.Distinct().Sum(int.Parse);
    }

    private static void CalculateReacheableNumbers(
        string number,
        int currentButtonPresses,
        int maximumButtonPresses,
        IEnumerable<IButton> buttons,
        Dictionary<(string, IButton), string> resultByNumberAndButton)
    {
        if (currentButtonPresses >= maximumButtonPresses) { return; }

        foreach (var button in buttons)
        {
            if (!resultByNumberAndButton.TryGetValue((number, button), out var result))
            {
                result = button.Transform(number);
                resultByNumberAndButton[(number, button)] = result;
            }

            CalculateReacheableNumbers(
                number: result,
                currentButtonPresses: currentButtonPresses + 1,
                maximumButtonPresses,
                buttons,
                resultByNumberAndButton);
        }
    }

    public static int RunPart2(Input input)
    {
        var buttons = ParseButtons(input);

        const int MaximumDigits = 4;
        var currentButtonPresses = 0;
        HashSet<string> allNumbers = ["0"];
        HashSet<string> newNumbers = ["0"];

        do
        {
            currentButtonPresses++;
            var numbersInLastIteration = newNumbers;
            newNumbers = [];

            foreach (var number in numbersInLastIteration)
            {
                foreach (var button in buttons)
                {
                    var result = button.Transform(number);
                    if (!allNumbers.Contains(result) && result.Length <= MaximumDigits)
                    {
                        newNumbers.Add(result);
                        allNumbers.Add(result);
                    }
                }
            }
        }
        while (newNumbers.Count > 0);

        return allNumbers.Sum(int.Parse);
    }

    public static int RunPart1WithPart2Algorithm(Input input)
    {
        var buttons = ParseButtons(input);

        const int MaximumButtonPresses = 3;
        var currentButtonPresses = 0;
        HashSet<string> allNumbers = ["0"];
        HashSet<string> newNumbers = ["0"];

        do
        {
            currentButtonPresses++;
            var numbersInLastIteration = newNumbers;
            newNumbers = [];

            foreach (var number in numbersInLastIteration)
            {
                foreach (var button in buttons)
                {
                    var result = button.Transform(number);
                    if (!allNumbers.Contains(result))
                    {
                        newNumbers.Add(result);
                        allNumbers.Add(result);
                    }
                }
            }
        }
        while (currentButtonPresses < MaximumButtonPresses);

        return allNumbers.Sum(int.Parse);
    }
}
