using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → DST.</summary>
public sealed class WmfToDstLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to DST";
}
