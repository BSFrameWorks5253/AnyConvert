using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → PES.</summary>
public sealed class WmfToPesLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to PES";
}
