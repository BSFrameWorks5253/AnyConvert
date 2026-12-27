using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → AU.</summary>
public sealed class M4rToAuLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to AU";
}
