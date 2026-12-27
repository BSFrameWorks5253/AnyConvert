using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → MKA.</summary>
public sealed class QtaToMkaLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to MKA";
}
