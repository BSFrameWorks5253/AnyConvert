using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → WMF.</summary>
public sealed class FodgToWmfLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to WMF";
}
