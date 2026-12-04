namespace Solutions.Day04;

internal sealed class Solution : ISolution<Solution, int, int>
{
    public static int RunPart1(Input input)
    {
        return input.Lines.Sum(barcode =>
        {
            Dictionary<int, List<string>> instructionsBySize = new() { { 0, [""] } };
            return GetMinimumInstructionSize(barcode, instructionsBySize);
        });
    }

    private static int GetMinimumInstructionSize(string barcode, Dictionary<int, List<string>> instructionsBySize)
    {
        const string Colors = "roygbv";

        var size = 1;

        while (true)
        {
            foreach (var previousSizeInstruction in instructionsBySize[size - 1])
            {
                for (var colorIndex = 0; colorIndex < Colors.Length; colorIndex++)
                {
                    var instruction = previousSizeInstruction + Colors[colorIndex];

                    if (instructionsBySize.TryGetValue(size, out var currentSizeInstructions))
                    {
                        currentSizeInstructions.Add(instruction);
                    }
                    else
                    {
                        currentSizeInstructions = [instruction];
                        instructionsBySize[size] = currentSizeInstructions;
                    }

                    if (DoesInstructionMatchBarcode(instruction, barcode))
                    {
                        return size;
                    }
                }
            }

            size++;
        }
    }

    private static bool DoesInstructionMatchBarcode(string instruction, string barcode)
    {
        for (var barcodeIndex = 0; barcodeIndex < barcode.Length; barcodeIndex++)
        {
            if (barcode[barcodeIndex] != '?' && barcode[barcodeIndex] != instruction[barcodeIndex % instruction.Length])
            {
                return false;
            }
        }

        return true;
    }

    public static int RunPart2(Input input)
    {
        var barcode = input.Text.ReplaceLineEndings(string.Empty);

        var instructionSize = 0;
        var wasSizeFound = false;

        while (!wasSizeFound)
        {
            instructionSize++;
            wasSizeFound = true;

        instruction: for (var instructionIndex = 0; instructionIndex < instructionSize; instructionIndex++)
            {
                var color = barcode[instructionIndex];
                for (var barcodeIndex = instructionIndex + instructionSize; barcodeIndex < barcode.Length; barcodeIndex += instructionSize)
                {
                    if (barcode[barcodeIndex] == '?') { continue; }

                    if (barcode[barcodeIndex] != color)
                    {
                        if (color == '?')
                        {
                            color = barcode[barcodeIndex];
                            continue;
                        }
                        else
                        {
                            wasSizeFound = false;
                            break instruction;
                        }
                    }
                }
            }
        }

        return instructionSize;
    }
}
