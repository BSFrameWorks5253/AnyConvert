using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → PES.</summary>
public sealed class CgmToPesLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to PES";
}
