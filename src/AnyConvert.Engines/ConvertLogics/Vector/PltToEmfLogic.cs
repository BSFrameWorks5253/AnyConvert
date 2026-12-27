using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → EMF.</summary>
public sealed class PltToEmfLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to EMF";
}
