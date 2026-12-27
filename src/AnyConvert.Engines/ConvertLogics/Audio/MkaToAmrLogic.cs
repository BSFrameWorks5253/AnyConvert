using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → AMR.</summary>
public sealed class MkaToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to AMR";
}
