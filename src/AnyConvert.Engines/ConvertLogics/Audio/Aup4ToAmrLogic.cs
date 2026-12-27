using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → AMR.</summary>
public sealed class Aup4ToAmrLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to AMR";
}
