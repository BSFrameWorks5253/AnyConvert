using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → CAF.</summary>
public sealed class Aup4ToCafLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to CAF";
}
