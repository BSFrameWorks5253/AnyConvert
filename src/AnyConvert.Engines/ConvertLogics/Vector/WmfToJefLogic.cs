using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → JEF.</summary>
public sealed class WmfToJefLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to JEF";
}
