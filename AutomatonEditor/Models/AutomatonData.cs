using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AutomatonEditor;

public class AutomatonData
{
    [JsonPropertyName("meta")]
    public MetaData Meta { get; set; } = new();

    [JsonPropertyName("states")]
    public List<StateData> States { get; set; } = new();

    [JsonPropertyName("transitions")]
    public List<TransitionData> Transitions { get; set; } = new();
}

public class MetaData
{
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("alphabet")]
    public List<string> Alphabet { get; set; } = new();

    [JsonPropertyName("created")]
    public string Created { get; set; } = string.Empty;
}

public class StateData
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("isStart")]
    public bool IsStart { get; set; }

    [JsonPropertyName("isAccepting")]
    public bool IsAccepting { get; set; }

    [JsonPropertyName("position")]
    public PositionData Position { get; set; } = new();

    [JsonPropertyName("appearance")]
    public AppearanceData Appearance { get; set; } = new();
}

public class PositionData
{
    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }
}

public class AppearanceData
{
    [JsonPropertyName("radius")]
    public double Radius { get; set; } = 25.0;

    [JsonPropertyName("fillColor")]
    public string FillColor { get; set; } = "#FFFFFF";

    [JsonPropertyName("strokeColor")]
    public string StrokeColor { get; set; } = "#000000";

    [JsonPropertyName("strokeThickness")]
    public double StrokeThickness { get; set; } = 2.0;
}

public class TransitionData
{
    [JsonPropertyName("fromStateId")]
    public int FromStateId { get; set; }

    [JsonPropertyName("toStateId")]
    public int ToStateId { get; set; }

    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
}
