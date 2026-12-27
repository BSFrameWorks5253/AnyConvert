using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → PS.</summary>
public sealed class WmfToPsLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to PS";
}
