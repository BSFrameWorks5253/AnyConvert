using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → AU.</summary>
public sealed class DffToAuLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to AU";
}
