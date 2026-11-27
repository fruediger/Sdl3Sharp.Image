using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video.Rendering;
using System.Runtime.CompilerServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class RendererExtensions
{
	/// <summary>
	/// Loads an image from a filesystem path into a texture
	/// </summary>
	/// <param name="renderer">The SDL_Renderer to use to create the texture</param>
	/// <param name="file">A path on the filesystem to load an image from</param>
	/// <returns>Returns a new texture, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Texture represents an image in GPU memory, usable by SDL's 2D Render API.
	/// This can be significantly more efficient than using a CPU-bound SDL_Surface if you don't need to manipulate the image directly after loading it.
	/// </para>
	/// <para>
	/// If the loaded image has transparency or a colorkey, a texture with an alpha channel will be created.
	/// Otherwise, SDL_image will attempt to create an SDL_Texture in the most format that most reasonably represents the image data (but in many cases, this will just end up being 32-bit RGB or 32-bit RGBA).
	/// </para>
	/// <para>
	/// There is a separate function to read files from an SDL_IOStream, if you need an i/o abstraction to provide data from anywhere instead of a simple filesystem read;
	/// that function is <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture_IO">IMG_LoadTexture_IO</see>().
	/// </para>
	/// <para>
	/// When done with the returned texture, the app should dispose of it with a call to SDL_DestroyTexture().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture">IMG_LoadTexture</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Texture.SDL_Texture* IMG_LoadTexture(Renderer.SDL_Renderer* renderer, byte* file);

	/// <summary>
	/// Loads an image from an SDL data source into a texture
	/// </summary>
	/// <param name="renderer">The SDL_Renderer to use to create the texture</param>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open.</param>
	/// <returns>Returns a new texture, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Texture represents an image in GPU memory, usable by SDL's 2D Render API.
	/// This can be significantly more efficient than using a CPU-bound SDL_Surface if you don't need to manipulate the image directly after loading it.
	/// </para>
	/// <para>
	/// If the loaded image has transparency or a colorkey, a texture with an alpha channel will be created.
	/// Otherwise, SDL_image will attempt to create an SDL_Texture in the most format that most reasonably represents the image data (but in many cases, this will just end up being 32-bit RGB or 32-bit RGBA).
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning, whether this function succeeds or not.
	/// SDL_image reads everything it needs from <c><paramref name="src"/></c> during this call in any case.
	/// </para>
	/// <para>
	/// There is a separate function to read files from disk without having to deal with SDL_IOStream:
	/// <c>IMG_LoadTexture(renderer, "filename.jpg")</c> will call this function and manage those details for you, determining the file type from the filename's extension.
	/// </para>
	/// <para>
	/// There is also <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTextureTyped_IO">IMG_LoadTextureTyped_IO()</see>,
	/// which is equivalent to this function except a file extension (like "BMP", "JPG", etc) can be specified, in case SDL_image cannot autodetect the file format.
	/// </para>
	/// <para>
	/// If you would rather decode an image to an SDL_Surface (a buffer of pixels in CPU memory), call <see href="https://wiki.libsdl.org/SDL3_image/IMG_Load">IMG_Load</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned texture, the app should dispose of it with a call to SDL_DestroyTexture().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture_IO">IMG_LoadTexture_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Texture.SDL_Texture* IMG_LoadTexture_IO(Renderer.SDL_Renderer* renderer, Stream.SDL_IOStream* src, CBool closeio);

	/// <summary>
	/// Loads an image from an SDL data source into a texture
	/// </summary>
	/// <param name="renderer">The SDL_Renderer to use to create the texture</param>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open.</param>
	/// <param name="type">A filename extension that represent this data ("BMP", "GIF", "PNG", etc)</param>
	/// <returns>Returns a new texture, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Texture represents an image in GPU memory, usable by SDL's 2D Render API.
	/// This can be significantly more efficient than using a CPU-bound SDL_Surface if you don't need to manipulate the image directly after loading it.
	/// </para>
	/// <para>
	/// If the loaded image has transparency or a colorkey, a texture with an alpha channel will be created.
	/// Otherwise, SDL_image will attempt to create an SDL_Texture in the most format that most reasonably represents the image data (but in many cases, this will just end up being 32-bit RGB or 32-bit RGBA).
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning, whether this function succeeds or not.
	/// SDL_image reads everything it needs from <c><paramref name="src"/></c> during this call in any case.
	/// </para>
	/// <para>
	/// Even though this function accepts a file type, SDL_image may still try other decoders that are capable of detecting file type from the contents of the image data, but may rely on the caller-provided type string for formats that it cannot autodetect.
	/// If <c><paramref name="type"/></c> is NULL, SDL_image will rely solely on its ability to guess the format.
	/// </para>
	/// <para>
	/// There is a separate function to read files from disk without having to deal with SDL_IOStream:
	/// <c>IMG_LoadTexture("filename.jpg")</c> will call this function and manage those details for you, determining the file type from the filename's extension.
	/// </para>
	/// <para>
	/// There is also <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture_IO">IMG_LoadTexture_IO</see>(),
	/// which is equivalent to this function except that it will rely on SDL_image to determine what type of data it is loading, much like passing a NULL for type.
	/// </para>
	/// <para>
	/// If you would rather decode an image to an SDL_Surface (a buffer of pixels in CPU memory), call <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTyped_IO">IMG_LoadTyped_IO</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned texture, the app should dispose of it with a call to SDL_DestroyTexture().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTextureTyped_IO">IMG_LoadTextureTyped_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Texture.SDL_Texture* IMG_LoadTextureTyped_IO(Renderer.SDL_Renderer* renderer, Stream.SDL_IOStream* src, CBool closeio, byte* type);
}
