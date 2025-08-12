namespace NexusCore.Domain.ValuesObject;

// Temperature Value Object
public sealed record Temperature
{
    private readonly decimal _value;
    private readonly TemperatureUnit _unit;

    public Temperature(decimal value, TemperatureUnit unit)
    {
        _value = value;
        _unit = unit;
    }
    public decimal Value => _value;
    public TemperatureUnit Unit => _unit;

    // Convert to Celsius for storage
    public decimal ToCelsius()
    {
        return _unit switch
        {
            TemperatureUnit.Celsius => _value,
            TemperatureUnit.Fahrenheit => (_value - 32) * 5 / 9,
            TemperatureUnit.Kelvin => _value - 273.15m,
            _ => _value
        };
    }

    public static Temperature FromCelsius(decimal value)
       => new Temperature(value, TemperatureUnit.Celsius);

    public int CompareTo(Temperature other)
    {
        if (other is null) return 1;
        return ToCelsius().CompareTo(other.ToCelsius());
    }

    public override string ToString() => $"{_value} {GetUnitSymbol()}";

    private string GetUnitSymbol() => _unit switch
    {
        TemperatureUnit.Celsius => "°C",
        TemperatureUnit.Fahrenheit => "°F",
        TemperatureUnit.Kelvin => "K",
        _ => ""
    };
}
