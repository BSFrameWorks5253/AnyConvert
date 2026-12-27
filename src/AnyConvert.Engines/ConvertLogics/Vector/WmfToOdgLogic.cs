using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → ODG.</summary>
public sealed class WmfToOdgLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to ODG";
}
