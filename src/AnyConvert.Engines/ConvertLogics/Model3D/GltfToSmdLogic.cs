using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → Studiomdl data (SMD).</summary>
public sealed class GltfToSmdLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to Studiomdl data (SMD)";
}
