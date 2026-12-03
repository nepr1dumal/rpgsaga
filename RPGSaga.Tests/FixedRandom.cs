namespace RPGSaga.Tests;

internal sealed class FixedRandom(int integer = 0, double fraction = 0) : Random
{
    public override int Next(int maxValue)
    {
        return integer < maxValue
            ? integer
            : throw new InvalidOperationException($"Fixed value {integer} exceeds the range for Next({maxValue}).");
    }

    public override double NextDouble() => fraction;
}
