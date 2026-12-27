using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → STL.</summary>
public sealed class GltfToStlLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to STL";
}
