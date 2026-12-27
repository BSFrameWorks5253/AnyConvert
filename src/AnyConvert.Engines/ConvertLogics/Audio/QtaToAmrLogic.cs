using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → AMR.</summary>
public sealed class QtaToAmrLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to AMR";
}
