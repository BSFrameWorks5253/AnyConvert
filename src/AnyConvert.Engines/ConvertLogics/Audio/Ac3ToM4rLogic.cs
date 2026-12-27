using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → M4R.</summary>
public sealed class Ac3ToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to M4R";
}
