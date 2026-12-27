using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → AU.</summary>
public sealed class M4aToAuLogic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to AU";
}
