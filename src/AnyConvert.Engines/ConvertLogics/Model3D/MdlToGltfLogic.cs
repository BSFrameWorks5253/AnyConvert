using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → glTF.</summary>
public sealed class MdlToGltfLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to glTF";
}
