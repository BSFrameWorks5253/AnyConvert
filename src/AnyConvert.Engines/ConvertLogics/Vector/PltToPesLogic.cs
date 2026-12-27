using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → PES.</summary>
public sealed class PltToPesLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to PES";
}
