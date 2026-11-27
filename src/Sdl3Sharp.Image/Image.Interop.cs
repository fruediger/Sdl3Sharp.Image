using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.SourceGeneration;
using System.Runtime.CompilerServices;

namespace Sdl3Sharp.Image;

partial class Image
{
	/// <summary>
	/// Gets the version of the dynamically linked SDL_image library
	/// </summary>
	/// <returns>Returns SDL_image version</returns>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_Version">IMG_Version</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl), typeof(CallConvSuppressGCTransition)])]
	internal static partial Version IMG_Version();
}
