using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → PS.</summary>
public sealed class PesToPsLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to PS";
}
