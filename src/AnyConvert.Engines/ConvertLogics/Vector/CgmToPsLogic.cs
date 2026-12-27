using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → PS.</summary>
public sealed class CgmToPsLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to PS";
}
