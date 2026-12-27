using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → EMF.</summary>
public sealed class OdgToEmfLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to EMF";
}
