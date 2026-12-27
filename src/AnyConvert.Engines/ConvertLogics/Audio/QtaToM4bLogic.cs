using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → M4B.</summary>
public sealed class QtaToM4bLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to M4B";
}
