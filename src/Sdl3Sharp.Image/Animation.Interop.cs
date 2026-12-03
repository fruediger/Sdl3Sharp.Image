using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.Input;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class Animation
{
	[StructLayout(LayoutKind.Sequential)]
	internal readonly struct IMG_Animation
	{
		public readonly int W;
		public readonly int H;
		public readonly int Count;
		public unsafe readonly Surface.SDL_Surface** Frames;
		public unsafe readonly int* Delays;
	}

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Creates an animated cursor from an animation
	/// </summary>
	/// <param name="animation">An animation to use to create an animated cursor</param>
	/// <param name="hot_x">The x position of the cursor hot spot</param>
	/// <param name="hot_y">The y position of the cursor hot spot</param>
	/// <returns>Returns the new cursor on success or NULL on failure; call SDL_GetError() for more information</returns>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimatedCursor">IMG_CreateAnimatedCursor</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial Cursor.SDL_Cursor* IMG_CreateAnimatedCursor(IMG_Animation* animation, int hot_x, int hot_y);

#endif

	/// <summary>
	/// Dispose of an <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see> and free its resources
	/// </summary>
	/// <param name="anim"><see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see> to dispose of</param>
	/// <remarks>
	/// <para>
	/// The provided <c><paramref name="anim"/></c> pointer is not valid once this call returns.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_FreeAnimation">IMG_FreeAnimation</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial void IMG_FreeAnimation(IMG_Animation* anim);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Loads an ANI animation directly from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream from which data will be read.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have an ANI image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally, it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_LoadANIAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadANIAnimation_IO(Stream.SDL_IOStream* src);

#endif

	/// <summary>
	/// Loads an animation from a file
	/// </summary>
	/// <param name="file">Path on the filesystem containing an animated image</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAnimation">IMG_LoadAnimation</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadAnimation(byte* file);

	/// <summary>
	/// Loads an animation from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning, whether this function succeeds or not.
	/// SDL_image reads everything it needs from <c><paramref name="src"/></c> during this call in any case.
	/// </para>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAnimation_IO">IMG_LoadAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadAnimation_IO(Stream.SDL_IOStream* src, CBool closeio);

	/// <summary>
	/// Loads an animation from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream that data will be read from</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("GIF", etc)</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// Even though this function accepts a file type, SDL_image may still try other decoders that are capable of detecting file type from the contents of the image data, but may rely on the caller-provided type string for formats that it cannot autodetect.
	/// If <c><paramref name="type"/></c> is NULL, SDL_image will rely solely on its ability to guess the format.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning, whether this function succeeds or not.
	/// SDL_image reads everything it needs from <c><paramref name="src"/></c> during this call in any case.
	/// </para>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAnimationTyped_IO">IMG_LoadAnimationTyped_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadAnimationTyped_IO(Stream.SDL_IOStream* src, CBool closeio, byte* type);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Loads an APNG animation directly from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream from which data will be read.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have an APNG image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally, it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAPNGAnimation_IO">IMG_LoadAPNGAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadAPNGAnimation_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads an AVIF animation directly from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream from which data will be read.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have an AVIF animation, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally, it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// <para>
	/// When done with the returned animation, the app should dispose of it with a call to <see href="https://wiki.libsdl.org/SDL3_image/IMG_LoadANIAnimation_IO">IMG_FreeAnimation</see>().
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadAVIFAnimation_IO">IMG_LoadAVIFAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadAVIFAnimation_IO(Stream.SDL_IOStream* src);

#endif

	/// <summary>
	/// Loads a GIF animation directly from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream from which data will be read.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a GIF image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally, it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadGIFAnimation_IO">IMG_LoadGIFAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadGIFAnimation_IO(Stream.SDL_IOStream* src);

	/// <summary>
	/// Loads a WEBP animation directly from an SDL_IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream from which data will be read.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_Animation">IMG_Animation</see>, or NULL on error</returns>
	/// <remarks>
	/// <para>
	/// If you know you definitely have a WEBP image, you can call this function, which will skip SDL_image's file format detection routines.
	/// Generally, it's better to use the abstract interfaces; also, there is only an SDL_IOStream interface available here.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_LoadWEBPAnimation_IO">IMG_LoadWEBPAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_Animation* IMG_LoadWEBPAnimation_IO(Stream.SDL_IOStream* src);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Saves an animation in ANI format to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream from which data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveANIAnimation_IO">IMG_SaveANIAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveANIAnimation_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an animation to a file
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="file">Path on the filesystem containing an animated image.</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// For formats that accept a quality, a default quality of 90 will be used.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAnimation">IMG_SaveAnimation</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAnimation(IMG_Animation* anim, byte* file);

	/// <summary>
	/// Saves an animation to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream that data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("GIF", etc)</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If you just want to save to a filename, you can use <see href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAnimation">IMG_SaveAnimation</see>() instead.
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// <para>
	/// For formats that accept a quality, a default quality of 90 will be used.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAnimationTyped_IO">IMG_SaveAnimationTyped_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAnimationTyped_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio, byte* type);

	/// <summary>
	/// Saves an animation in APNG format to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream from which data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAPNGAnimation_IO">IMG_SaveAPNGAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAPNGAnimation_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an animation in AVIF format to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream from which data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="quality">The desired quality, ranging between 0 (lowest) and 100 (highest)</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveAVIFAnimation_IO">IMG_SaveAVIFAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveAVIFAnimation_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio, int quality);

	/// <summary>
	/// Saves an animation in GIF format to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream from which data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveGIFAnimation_IO">IMG_SaveGIFAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveGIFAnimation_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio);

	/// <summary>
	/// Saves an animation in WEBP format to an SDL_IOStream
	/// </summary>
	/// <param name="anim">The animation to save</param>
	/// <param name="dst">An SDL_IOStream from which data will be written to</param>
	/// <param name="closeio">True to close/free the SDL_IOStream before returning, false to leave it open</param>
	/// <param name="quality">Between 0 and 100. For lossy, 0 gives the smallest size and 100 the largest. For lossless, this parameter is the amount of effort put into the compression: 0 is the fastest but gives larger files compared to the slowest, but best, 100.</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="dst"/></c> will be closed before returning, whether this function succeeds or not.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_SaveWEBPAnimation_IO">IMG_SaveWEBPAnimation_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_SaveWEBPAnimation_IO(IMG_Animation* anim, Stream.SDL_IOStream* dst, CBool closeio, float quality);

#endif
}
