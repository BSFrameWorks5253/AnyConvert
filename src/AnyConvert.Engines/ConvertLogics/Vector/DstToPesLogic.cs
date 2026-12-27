using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → PES.</summary>
public sealed class DstToPesLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to PES";
}
