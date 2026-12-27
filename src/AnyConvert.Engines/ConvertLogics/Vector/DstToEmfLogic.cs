using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → EMF.</summary>
public sealed class DstToEmfLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to EMF";
}
