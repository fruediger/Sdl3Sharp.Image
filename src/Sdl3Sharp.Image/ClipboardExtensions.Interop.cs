#if SDL_IMAGE3_4_0_OR_GREATER

using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video;
using System.Runtime.CompilerServices;

namespace Sdl3Sharp.Image;

partial class ClipboardExtensions
{
	/// <summary>
	/// Gets the image currently in the clipboard
	/// </summary>
	/// <returns>Returns a new SDL surface, or NULL if no supported image is available</returns>
	/// <remarks>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_GetClipboardImage">IMG_GetClipboardImage</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_GetClipboardImage();
}

#endif
