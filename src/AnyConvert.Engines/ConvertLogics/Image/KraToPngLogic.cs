using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → PNG.</summary>
public sealed class KraToPngLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to PNG";
}
