using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → WMF.</summary>
public sealed class OdgToWmfLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to WMF";
}
