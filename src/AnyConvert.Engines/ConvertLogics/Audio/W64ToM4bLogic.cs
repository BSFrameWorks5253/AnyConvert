using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → M4B.</summary>
public sealed class W64ToM4bLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to M4B";
}
