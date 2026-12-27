using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → M4A.</summary>
public sealed class QtaToM4aLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to M4A";
}
