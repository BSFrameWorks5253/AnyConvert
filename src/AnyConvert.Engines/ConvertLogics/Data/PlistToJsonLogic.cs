using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → JSON.</summary>
public sealed class PlistToJsonLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to JSON";
}
