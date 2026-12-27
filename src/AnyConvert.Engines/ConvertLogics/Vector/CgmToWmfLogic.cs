using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → WMF.</summary>
public sealed class CgmToWmfLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to WMF";
}
