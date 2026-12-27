using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → WMF.</summary>
public sealed class PltToWmfLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to WMF";
}
