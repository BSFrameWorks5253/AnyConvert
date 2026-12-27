using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → WMA.</summary>
public sealed class ApeToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to WMA";
}
