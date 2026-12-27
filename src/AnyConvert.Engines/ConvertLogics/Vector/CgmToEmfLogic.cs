using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → EMF.</summary>
public sealed class CgmToEmfLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to EMF";
}
