using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → ODG.</summary>
public sealed class PsToOdgLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to ODG";
}
