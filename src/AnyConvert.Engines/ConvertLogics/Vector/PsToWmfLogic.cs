using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → WMF.</summary>
public sealed class PsToWmfLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to WMF";
}
