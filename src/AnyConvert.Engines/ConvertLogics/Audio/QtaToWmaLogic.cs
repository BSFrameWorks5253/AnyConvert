using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → WMA.</summary>
public sealed class QtaToWmaLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to WMA";
}
