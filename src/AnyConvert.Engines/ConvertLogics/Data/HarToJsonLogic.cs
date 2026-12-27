using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → JSON.</summary>
public sealed class HarToJsonLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to JSON";
}
