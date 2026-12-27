using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → AC3.</summary>
public sealed class QtaToAc3Logic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to AC3";
}
