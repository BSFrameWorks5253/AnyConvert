using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → ACT (Adobe Color Table).</summary>
public sealed class HarToActLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to ACT (Adobe Color Table)";
}
