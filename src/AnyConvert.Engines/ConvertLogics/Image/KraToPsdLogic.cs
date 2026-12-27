using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → PSD.</summary>
public sealed class KraToPsdLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to PSD";
}
