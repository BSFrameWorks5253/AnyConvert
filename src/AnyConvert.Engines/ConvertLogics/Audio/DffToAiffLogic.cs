using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → AIFF.</summary>
public sealed class DffToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to AIFF";
}
