using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using System.Runtime.CompilerServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class StreamExtensions
{
	/// <summary>
	/// Detects ANI animated cursor data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is ANI animated cursor data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isANI">IMG_isANI</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isANI(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects AVIF image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is AVIF data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isAVIF">IMG_isAVIF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isAVIF(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects BMP image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is BMP data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isBMP">IMG_isBMP</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isBMP(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects CUR image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is CUR data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isCUR">IMG_isCUR</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isCUR(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects GIF image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is GIF data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isGIF">IMG_isGIF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isGIF(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects ICO image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is ICO data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isICO">IMG_isICO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isICO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects JPG image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is JPG data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isJPG">IMG_isJPG</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isJPG(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects JXL image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is JXL data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isJXL">IMG_isJXL</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isJXL(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects LBM image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is LBM data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isLBM">IMG_isLBM</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isLBM(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects PCX image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is PCX data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isPCX">IMG_isPCX</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isPCX(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects PNG image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is PNG data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isPNG">IMG_isPNG</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isPNG(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects PNM image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is PNM data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isPNM">IMG_isPNM</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isPNM(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects QOI image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is QOI data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isQOI">IMG_isQOI</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isQOI(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects SVG image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is SVG data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isSVG">IMG_isSVG</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isSVG(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects TIFF image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is TIFF data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isTIF">IMG_isTIF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isTIF(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects WEBP image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is WEBP data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isWEBP">IMG_isWEBP</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isWEBP(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects XCF image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is XCF data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isXCF">IMG_isXCF</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isXCF(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects XPM image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is XPM data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isXPM">IMG_isXPM</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isXPM(Stream.SDL_IOStream* src);

	/// <summary>
	/// Detects XV image data on a readable/seekable SDL_IOStream
	/// </summary>
	/// <param name="src">A seekable/readable SDL_IOStream to provide image data</param>
	/// <returns>Returns true if this is XV data, false otherwise</returns>
	/// <remarks>
	/// <para>
	/// This function attempts to determine if a file is a given filetype, reading the least amount possible from the SDL_IOStream (usually a few bytes).
	/// </para>
	/// <para>
	/// There is no distinction made between "not the filetype in question" and basic i/o errors.
	/// </para>
	/// <para>
	/// This function will always attempt to seek <c><paramref name="src"/></c> back to where it started when this function was called, but it will not report any errors in doing so,
	/// but assuming seeking works, this means you can immediately use this with a different <see href="https://wiki.libsdl.org/SDL3_image/IMG_isTYPE">IMG_isTYPE</see> function, or load the image without further seeking.
	/// </para>
	/// <para>
	/// You do not need to call this function to load data; SDL_image can work to determine file type in many cases in its standard load functions.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_isXV">IMG_isXV</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_isXV(Stream.SDL_IOStream* src);
}
