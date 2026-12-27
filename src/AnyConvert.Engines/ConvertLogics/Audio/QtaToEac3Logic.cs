using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → E-AC3.</summary>
public sealed class QtaToEac3Logic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to E-AC3";
}
