using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → AMR.</summary>
public sealed class SpxToAmrLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to AMR";
}
