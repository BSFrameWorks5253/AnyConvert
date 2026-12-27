using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → EMF.</summary>
public sealed class WmfToEmfLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to EMF";
}
