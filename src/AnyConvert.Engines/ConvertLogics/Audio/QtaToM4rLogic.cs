using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → M4R.</summary>
public sealed class QtaToM4rLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to M4R";
}
