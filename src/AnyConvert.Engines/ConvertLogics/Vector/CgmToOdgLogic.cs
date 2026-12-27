using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → ODG.</summary>
public sealed class CgmToOdgLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to ODG";
}
