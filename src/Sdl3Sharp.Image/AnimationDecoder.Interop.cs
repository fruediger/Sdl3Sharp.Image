#if SDL_IMAGE3_4_0_OR_GREATER

using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class AnimationDecoder
{
	// Used for opaque pointers
	[StructLayout(LayoutKind.Sequential)]
	internal readonly struct IMG_AnimationDecoder;

	/// <summary>
	/// Closes an animation decoder, finishing any decoding
	/// </summary>
	/// <param name="decoder">The decoder to close.</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// Calling this function frees the animation decoder, and returns the final status of the decoding process.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CloseAnimationDecoder">IMG_CloseAnimationDecoder</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_CloseAnimationDecoder(IMG_AnimationDecoder* decoder);

	/// <summary>
	/// Creates a decoder to read a series of images from a file
	/// </summary>
	/// <param name="file">The file containing a series of images.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationDecoder">IMG_AnimationDecoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// These animation types are currently supported:
	/// <list type="bullet">
	/// <item><description>ANI</description></item>
	/// <item><description>APNG</description></item>
	/// <item><description>AVIFS</description></item>
	/// <item><description>GIF</description></item>
	/// <item><description>WEBP</description></item>
	/// </list>
	/// The file type is determined from the file extension, e.g. "file.webp" will be decoded using WEBP.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationDecoder">IMG_CreateAnimationDecoder</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoder(byte* file);

	/// <summary>
	/// Creates a decoder to read a series of images from an IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream containing a series of images</param>
	/// <param name="closeio">True to close the SDL_IOStream when done, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("WEBP", etc)</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationDecoder">IMG_AnimationDecoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// These animation types are currently supported:
	/// <list type="bullet">
	/// <item><description>ANI</description></item>
	/// <item><description>APNG</description></item>
	/// <item><description>AVIFS</description></item>
	/// <item><description>GIF</description></item>
	/// <item><description>WEBP</description></item>
	/// </list>
	/// </para>
	/// <para>
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning if this function fails, or when the animation decoder is closed if this function succeeds.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationDecoder_IO">IMG_CreateAnimationDecoder_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoder_IO(Stream.SDL_IOStream* src, CBool closeio, byte* type);

	/// <summary>
	/// Creates an animation decoder with the specified properties
	/// </summary>
	/// <param name="props">The properties of the animation decoder.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationDecoder">IMG_AnimationDecoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// These animation types are currently supported:
	/// <list type="bullet">
	/// <item><description>ANI</description></item>
	/// <item><description>APNG</description></item>
	/// <item><description>AVIFS</description></item>
	/// <item><description>GIF</description></item>
	/// <item><description>WEBP</description></item>
	/// </list>
	/// </para>
	/// <para>
	/// These are the supported properties:
	/// <list type="bullet">
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING</c></see></term>
	///			<description>The file to load, if an SDL_IOStream isn't being used. This is required if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER"><c>IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER</c></see> isn't set.</description>		
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER"><c>IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_POINTER</c></see></term>
	///			<description>An SDL_IOStream containing a series of images. This should not be closed until the animation decoder is closed. This is required if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING</c></see> isn't set.</description>		
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN"><c>IMG_PROP_ANIMATION_DECODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN</c></see></term>
	///			<description>True if closing the animation decoder should also close the associated SDL_IOStream</description>		
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_TYPE_STRING"><c>IMG_PROP_ANIMATION_DECODER_CREATE_TYPE_STRING</c></see></term>
	///			<description>The input file type, e.g. "webp", defaults to the file extension if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_DECODER_CREATE_FILENAME_STRING</c></see> is set</description>		
	///		</item>
	/// </list>
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationDecoderWithProperties">IMG_CreateAnimationDecoderWithProperties</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationDecoder* IMG_CreateAnimationDecoderWithProperties(uint props);

	/// <summary>
	/// Gets the next frame in an animation decoder
	/// </summary>
	/// <param name="decoder">The animation decoder</param>
	/// <param name="frame">A pointer filled in with the SDL_Surface for the next frame in the animation</param>
	/// <param name="duration">Rhe duration of the frame, usually in milliseconds but can be other units if the <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER"><c>IMG_PROP_ANIMATION_DECODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER</c></see> property is set when creating the decoder</param>
	/// <returns>Returns true on success or false on failure and when no more frames are available; call <see href="https://wiki.libsdl.org/SDL3_image/IMG_GetAnimationDecoderStatus">IMG_GetAnimationDecoderStatus</see>() or SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// This function decodes the next frame in the animation decoder, returning it as an SDL_Surface. The returned surface should be freed with SDL_DestroySurface() when no longer needed.
	/// </para>
	/// <para>
	/// If the animation decoder has no more frames or an error occurred while decoding the frame, this function returns false. In that case, please call SDL_GetError() for more information.
	/// If SDL_GetError() returns an empty string, that means there are no more available frames. If SDL_GetError() returns a valid string, that means the decoding failed.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_GetAnimationDecoderFrame">IMG_GetAnimationDecoderFrame</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_GetAnimationDecoderFrame(IMG_AnimationDecoder* decoder, Surface.SDL_Surface** frame, ulong* duration);

	/// <summary>
	/// Gets the properties of an animation decoder
	/// </summary>
	/// <param name="decoder">The animation decoder</param>
	/// <returns>Returns the properties ID of the animation decoder, or 0 if there are no properties; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// This function returns the properties of the animation decoder, which holds information about the underlying image such as description, copyright text and loop count.
	/// </para>
	/// <para>
	/// <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_METADATA_LOOP_COUNT_NUMBER"><c>IMG_PROP_METADATA_LOOP_COUNT_NUMBER</c></see>, if present, specifies the number of times to play the animation, with 0 meaning loop continuously.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_GetAnimationDecoderProperties">IMG_GetAnimationDecoderProperties</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial uint IMG_GetAnimationDecoderProperties(IMG_AnimationDecoder* decoder);

	/// <summary>
	/// Gets the decoder status indicating the current state of the decoder
	/// </summary>
	/// <param name="decoder">The decoder to get the status of.</param>
	/// <returns>Returns the status of the underlying decoder, or <see href="https://wiki.libsdl.org/SDL3_image/IMG_DECODER_STATUS_INVALID">IMG_DECODER_STATUS_INVALID</see> if the given decoder is invalid</returns>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_GetAnimationDecoderStatus">IMG_GetAnimationDecoderStatus</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial AnimationDecoderStatus IMG_GetAnimationDecoderStatus(IMG_AnimationDecoder* decoder);

	/// <summary>
	/// Resets an animation decoder
	/// </summary>
	/// <param name="decoder">The decoder to reset</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// Calling this function resets the animation decoder, allowing it to start from the beginning again.
	/// This is useful if you want to decode the frame sequence again without creating a new decoder.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_ResetAnimationDecoder">IMG_ResetAnimationDecoder</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_ResetAnimationDecoder(IMG_AnimationDecoder* decoder);
}

#endif
