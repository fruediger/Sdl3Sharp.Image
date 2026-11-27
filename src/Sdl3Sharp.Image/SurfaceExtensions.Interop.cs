using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video;
using System.Runtime.CompilerServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class SurfaceExtensions
{
	/// <summary>
	/// Loads an image from a filesystem path into a software surface
	/// </summary>
	/// <param name="file">A path on the filesystem to load an image from</param>
	/// <returns>Returns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Surface is a buffer of pixels in memory accessible by the CPU. Use this if you plan to hand the data to something else or manipulate it further in code.
	/// </para>
	/// <para>
	/// There are no guarantees about what format the new SDL_Surface data will be; in many cases, SDL_image will attempt to supply a surface that exactly matches the provided image,
	/// but in others it might have to convert (either because the image is in a format that SDL doesn't directly support or because it's compressed data that could reasonably uncompress to various formats and SDL_image had to pick one).
	/// You can inspect an SDL_Surface for its specifics, and use SDL_ConvertSurface to then migrate to any supported format.
	/// </para>
	/// <para>
	/// If the image format supports a transparent pixel, SDL will set the colorkey for the surface. You can enable RLE acceleration on the surface afterwards by calling: SDL_SetSurfaceColorKey(image, SDL_RLEACCEL, image->format->colorkey);
	/// </para>
	/// <para>
	/// There is a separate function to read files from an SDL_IOStream, if you need an i/o abstraction to provide data from anywhere instead of a simple filesystem read;
	/// that function is <see href="https://wiki.libsdl.org/SDL3_image/IMG_Load_IO">IMG_Load_IO</see>().
	/// </para>
	/// <para>
	/// If you are using SDL's 2D rendering API, there is an equivalent call to load images directly into an SDL_Texture for use by the GPU without using a software surface:
	/// call <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture">IMG_LoadTexture</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3/SDL_DestroySurface">SDL_DestroySurface</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_Load">IMG_Load</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_Load(byte* file);

	/// <summary>
	/// Loads an image from an SDL data source into a software surface
	/// </summary>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Surface is a buffer of pixels in memory accessible by the CPU. Use this if you plan to hand the data to something else or manipulate it further in code.
	/// </para>
	/// <para>
	/// There are no guarantees about what format the new SDL_Surface data will be; in many cases, SDL_image will attempt to supply a surface that exactly matches the provided image,
	/// but in others it might have to convert (either because the image is in a format that SDL doesn't directly support or because it's compressed data that could reasonably uncompress to various formats and SDL_image had to pick one).
	/// You can inspect an SDL_Surface for its specifics, and use SDL_ConvertSurface to then migrate to any supported format.
	/// </para>
	/// <para>
	/// If the image format supports a transparent pixel, SDL will set the colorkey for the surface. You can enable RLE acceleration on the surface afterwards by calling: SDL_SetSurfaceColorKey(image, SDL_RLEACCEL, image->format->colorkey);
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning, whether this function succeeds or not.
	/// SDL_image reads everything it needs from <c><paramref name="src"/></c> during this call in any case.
	/// </para>
	/// <para>
	/// There is a separate function to read files from disk without having to deal with SDL_IOStream: <c>IMG_Load("filename.jpg")</c> will call this function and manage those details for you, determining the file type from the filename's extension.
	/// </para>
	/// <para>
	/// There is also <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTyped_IO">IMG_LoadTyped_IO</see>(), which is equivalent to this function except a file extension (like "BMP", "JPG", etc) can be specified,
	/// in case SDL_image cannot autodetect the file format.
	/// </para>
	/// <para>
	/// If you are using SDL's 2D rendering API, there is an equivalent call to load images directly into an SDL_Texture for use by the GPU without using a software surface:
	/// call <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTexture">IMG_LoadTexture</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_Load_IO">IMG_Load_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_Load_IO(Stream.SDL_IOStream* src, CBool closeio);

	/// <summary>
	/// Loads a AVIF image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a AVIF image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAVIF_IO">IMG_LoadAVIF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadAVIF_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a BMP image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a BMP image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadBMP_IO">IMG_LoadBMP_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadBMP_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a CUR image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a CUR image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadCUR_IO">IMG_LoadCUR_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadCUR_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a GIF image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a GIF image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadGIF_IO">IMG_LoadGIF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadGIF_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a ICO image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a ICO image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadICO_IO">IMG_LoadICO_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadICO_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a JPG image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a JPG image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadJPG_IO">IMG_LoadJPG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadJPG_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a JXL image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a JXL image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadJXL_IO">IMG_LoadJXL_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadJXL_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a LBM image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a LBM image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadLBM_IO">IMG_LoadLBM_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadLBM_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a PCX image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a PCX image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadPCX_IO">IMG_LoadPCX_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadPCX_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a PNG image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a PNG image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadPNG_IO">IMG_LoadPNG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadPNG_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a PNM image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a PNM image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadPNM_IO">IMG_LoadPNM_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadPNM_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a QOI image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a QOI image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadQOI_IO">IMG_LoadQOI_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadQOI_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads an SVG image, scaled to a specific size
	/// </summary>
	/// <param name="src">An SDL_IOStream to load SVG data from</param>
	/// <param name="width">Desired width of the generated surface, in pixels</param>
	/// <param name="height">Desired height of the generated surface, in pixels</param>
	/// <returns>Returns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// Since SVG files are resolution-independent, you specify the size you would like the output image to be and it will be generated at those dimensions.
	/// </para>
	/// <para>
	/// Either width or height may be 0 and the image will be auto-sized to preserve aspect ratio.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadSizedSVG_IO">IMG_LoadSizedSVG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadSizedSVG_IO(Stream.SDL_IOStream* src, int width, int height);

	/// <summary>
	/// Loads a SVG image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a SVG image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadSVG_IO">IMG_LoadSVG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadSVG_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a TGA image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a TGA image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTGA_IO">IMG_LoadTGA_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadTGA_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a TIFF image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a TIFF image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTIF_IO">IMG_LoadTIF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadTIF_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Load an image from an SDL data source into a software surface
	/// </summary>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("BMP", "GIF", "PNG", etc)</param>
	/// <returns>eturns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// An SDL_Surface is a buffer of pixels in memory accessible by the CPU. Use this if you plan to hand the data to something else or manipulate it further in code.
	/// </para>
	/// <para>
	/// There are no guarantees about what format the new SDL_Surface data will be; in many cases, SDL_image will attempt to supply a surface that exactly matches the provided image,
	/// but in others it might have to convert (either because the image is in a format that SDL doesn't directly support or because it's compressed data that could reasonably uncompress to various formats and SDL_image had to pick one).
	/// You can inspect an SDL_Surface for its specifics, and use SDL_ConvertSurface to then migrate to any supported format.
	/// </para>
	/// <para>
	/// If the image format supports a transparent pixel, SDL will set the colorkey for the surface. You can enable RLE acceleration on the surface afterwards by calling: SDL_SetSurfaceColorKey(image, SDL_RLEACCEL, image->format->colorkey);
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
	/// <c>IMG_Load("filename.jpg")</c> will call this function and manage those details for you, determining the file type from the filename's extension.
	/// </para>
	/// <para>
	/// There is also <see href="https://wiki.libsdl.org/SDL3_image/IMG_Load_IO">IMG_Load_IO</see>(),
	/// which is equivalent to this function except that it will rely on SDL_image to determine what type of data it is loading, much like passing a NULL for type.
	/// </para>
	/// <para>
	/// If you are using SDL's 2D rendering API, there is an equivalent call to load images directly into an SDL_Texture for use by the GPU without using a software surface:
	/// call <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadTextureTyped_IO">IMG_LoadTextureTyped_IO</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso hcref="https://wiki.libsdl.org/SDL3_image/IMG_LoadTyped_IO">IMG_LoadTyped_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadTyped_IO(Stream.SDL_IOStream* src, CBool closeio, byte* type);

	/// <summary>
	/// Loads a WEBP image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a WEBP image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadWEBP_IO">IMG_LoadWEBP_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadWEBP_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a XCF image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a XCF image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadXCF_IO">IMG_LoadXCF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadXCF_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a XPM image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a XPM image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadXPM_IO">IMG_LoadXPM_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadXPM_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a XV image directly
	/// </summary>
	/// <param name="src">An SDL_IOStream to load image data from</param>
	/// <returns>Returns SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a XV image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadXV_IO">IMG_LoadXV_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_LoadXV_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads an XPM image from a memory array
	/// </summary>
	/// <param name="xpm">A null-terminated array of strings that comprise XPM data</param>
	/// <returns>Returns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// The returned surface will be an 8bpp indexed surface, if possible, otherwise it will be 32bpp.
	/// If you always want 32-bit data, use <see href="https://wiki.libsdl.org/SDL3_image/IMG_ReadXPMFromArrayToRGB888">IMG_ReadXPMFromArrayToRGB888</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_ReadXPMFromArray">IMG_ReadXPMFromArray</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_ReadXPMFromArray(byte** xpm);

	/// <summary>
	/// Loads an XPM image from a memory array
	/// </summary>
	/// <param name="xpm">A null-terminated array of strings that comprise XPM data</param>
	/// <returns>Returns a new SDL surface, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// The returned surface will always be a 32-bit RGB surface. If you want 8-bit indexed colors (and the XPM data allows it),
	/// use <see href="https://wiki.libsdl.org/SDL3_image/IMG_ReadXPMFromArray">IMG_ReadXPMFromArray</see>() instead.
	/// </para>
	/// <para>
	/// When done with the returned surface, the app should dispose of it with a call to SDL_DestroySurface().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_ReadXPMFromArrayToRGB888">IMG_ReadXPMFromArrayToRGB888</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Surface.SDL_Surface* IMG_ReadXPMFromArrayToRGB888(byte** xpm);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Saves an SDL_Surface into an image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// <para>
	/// For formats that accept a quality, a default quality of 90 will be used.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_Save">IMG_Save</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_Save(Surface.SDL_Surface* surface, byte* file);

#endif

	/// <summary>
	/// Saves an SDL_Surface into a AVIF image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <param name="quality">The desired quality, ranging between 0 (lowest) and 100 (highest)</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAVIF">IMG_SaveAVIF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAVIF(Surface.SDL_Surface* surface, byte* file, int quality);

	/// <summary>
	/// Saves an SDL_Surface into a AVIF image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="quality">The desired quality, ranging between 0 (lowest) and 100 (highest)</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAVIF">IMG_SaveAVIF</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAVIF_IO">IMG_SaveAVIF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAVIF_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio, int quality);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Saves an SDL_Surface into a BMP image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveBMP">IMG_SaveBMP</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveBMP(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into a BMP image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveBMP">IMG_SaveBMP</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveBMP_IO">IMG_SaveBMP_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveBMP_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an SDL_Surface into a CUR image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveCUR">IMG_SaveCUR</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveCUR(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into a CUR image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveCUR">IMG_SaveCUR</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveCUR_IO">IMG_SaveCUR_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveCUR_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an SDL_Surface into a GIF image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveGIF">IMG_SaveGIF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveGIF(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into a GIF image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveGIF">IMG_SaveGIF</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveGIF_IO">IMG_SaveGIF_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveGIF_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an SDL_Surface into a ICO image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveICO">IMG_SaveICO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveICO(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into a ICO image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveICO">IMG_SaveICO</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveICO_IO">IMG_SaveICO_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveICO_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

#endif

	/// <summary>
	/// Saves an SDL_Surface into a JPEG image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <param name="quality">[0; 33] is Lowest quality, [34; 66] is Middle quality, [67; 100] is Highest quality</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveJPG">IMG_SaveJPG</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveJPG(Surface.SDL_Surface* surface, byte* file, int quality);

	/// <summary>
	/// Saves an SDL_Surface into JPEG image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="quality">[0; 33] is Lowest quality, [34; 66] is Middle quality, [67; 100] is Highest quality</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveJPG">IMG_SaveJPG</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveJPG_IO">IMG_SaveJPG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveJPG_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio, int quality);

	/// <summary>
	/// Saves an SDL_Surface into a PNG image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SavePNG">IMG_SavePNG</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SavePNG(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into PNG image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SavePNG">IMG_SavePNG</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SavePNG_IO">IMG_SavePNG_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SavePNG_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Saves an SDL_Surface into a TGA image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveTGA">IMG_SaveTGA</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveTGA(Surface.SDL_Surface* surface, byte* file);

	/// <summary>
	/// Saves an SDL_Surface into TGA image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveTGA">IMG_SaveTGA</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveTGA_IO">IMG_SaveTGA_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveTGA_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an SDL_Surface into formatted image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("BMP", "GIF", "PNG", etc).</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_Save">IMG_Save</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// <para>
	/// For formats that accept a quality, a default quality of 90 will be used.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveTyped_IO">IMG_SaveTyped_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveTyped_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio, byte* type);

	/// <summary>
	/// Saves an SDL_Surface into a WEBP image file
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="file">Path on the filesystem to write new file to</param>
	/// <param name="quality">Between 0 and 100. For lossy, 0 gives the smallest size and 100 the largest. For lossless, this parameter is the amount of effort put into the compression: 0 is the fastest but gives larger files compared to the slowest, but best, 100.</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If the file already exists, it will be overwritten.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveWEBP">IMG_SaveWEBP</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveWEBP(Surface.SDL_Surface* surface, byte* file, float quality);

	/// <summary>
	/// Saves an SDL_Surface into WEBP image data, via an SDL_IOStream
	/// </summary>
	/// <param name="surface">The SDL surface to save</param>
	/// <param name="dst">The SDL_IOStream to save the image data to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="quality">Between 0 and 100. For lossy, 0 gives the smallest size and 100 the largest. For lossless, this parameter is the amount of effort put into the compression: 0 is the fastest but gives larger files compared to the slowest, but best, 100.</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveWEBP">IMG_SaveWEBP</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveWEBP_IO">IMG_SaveWEBP_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveWEBP_IO(Surface.SDL_Surface* surface, Stream.SDL_IOStream* dst, CBool closeio, float quality);

#endif
}
