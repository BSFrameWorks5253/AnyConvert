using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → WMF.</summary>
public sealed class DstToWmfLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to WMF";
}
