using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → ACT (Adobe Color Table).</summary>
public sealed class PlistToActLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to ACT (Adobe Color Table)";
}
