using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → PS.</summary>
public sealed class VsdToPsLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to PS";
}
