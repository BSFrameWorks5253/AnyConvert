using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → WMF.</summary>
public sealed class VsdToWmfLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to WMF";
}
