using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → M4R.</summary>
public sealed class WebaToM4rLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to M4R";
}
