using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → M4B.</summary>
public sealed class SpxToM4bLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to M4B";
}
