#if SDL_IMAGE3_4_0_OR_GREATER

using Sdl3Sharp.Image.Internal.Interop;
using Sdl3Sharp.IO;
using Sdl3Sharp.SourceGeneration;
using Sdl3Sharp.Video;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CBool = Sdl3Sharp.Internal.Interop.CBool;

namespace Sdl3Sharp.Image;

partial class AnimationEncoder
{
	// Used for opaque pointers
	[StructLayout(LayoutKind.Sequential)]
	internal readonly struct IMG_AnimationEncoder;

	/// <summary>
	/// Adds a frame to an animation encoder
	/// </summary>
	/// <param name="encoder">The receiving images</param>
	/// <param name="surface">The surface to add as the next frame in the animation</param>
	/// <param name="duration">The duration of the frame, usually in milliseconds but can be other units if the <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER</c></see> property is set when creating the encoder</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_AddAnimationEncoderFrame">IMG_AddAnimationEncoderFrame</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_AddAnimationEncoderFrame(IMG_AnimationEncoder* encoder, Surface.SDL_Surface* surface, ulong duration);

	/// <summary>
	/// Closes an animation encoder, finishing any encoding
	/// </summary>
	/// <param name="encoder">The encoder to close</param>
	/// <returns>Returns true on success or false on failure; call SDL_GetError() for more information</returns>
	/// <remarks>
	/// <para>
	/// Calling this function frees the animation encoder, and returns the final status of the encoding process.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CloseAnimationEncoder">IMG_CloseAnimationEncoder</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial CBool IMG_CloseAnimationEncoder(IMG_AnimationEncoder* encoder);

	/// <summary>
	/// Creates an encoder to save a series of images to a file
	/// </summary>
	/// <param name="file">The file where the animation will be saved</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationEncoder">IMG_AnimationEncoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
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
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationEncoder">IMG_CreateAnimationEncoder</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoder(byte* file);

	/// <summary>
	/// Creates an encoder to save a series of images to an IOStream
	/// </summary>
	/// <param name="src">An SDL_IOStream that will be used to save the stream</param>
	/// <param name="closeio">True to close the SDL_IOStream when done, false to leave it open</param>
	/// <param name="type">A filename extension that represent this data ("WEBP", etc)</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationEncoder">IMG_AnimationEncoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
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
	/// If <c><paramref name="closeio"/></c> is true, <c><paramref name="src"/></c> will be closed before returning if this function fails, or when the animation encoder is closed if this function succeeds.
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationEncoder_IO">IMG_CreateAnimationEncoder_IO</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoder_IO(Stream.SDL_IOStream* src, CBool closeio, byte* type);

	/// <summary>
	/// Creates an animation encoder with the specified properties
	/// </summary>
	/// <param name="props">The properties of the animation encoder.</param>
	/// <returns>Returns a new <see href="https://wiki.libsdl.org/SDL3_image/IMG_AnimationEncoder">IMG_AnimationEncoder</see>, or NULL on failure; call SDL_GetError() for more information</returns>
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
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING</c></see></term>
	///			<description>The file to save, if an SDL_IOStream isn't being used. This is required if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER</c></see> isn't set.</description>		
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_POINTER</c></see></term>
	///			<description>An SDL_IOStream that will be used to save the stream. This should not be closed until the animation encoder is closed. This is required if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING</c></see> isn't set.</description>		
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_IOSTREAM_AUTOCLOSE_BOOLEAN</c></see></term>
	///			<description>True if closing the animation encoder should also close the associated SDL_IOStream</description>
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_TYPE_STRING"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_TYPE_STRING</c></see></term>
	///			<description>The output file type, e.g. "webp", defaults to the file extension if <see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_FILENAME_STRING</c></see> is set</description>
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_QUALITY_NUMBER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_QUALITY_NUMBER</c></see></term>
	///			<description>The compression quality, in the range of 0 to 100. The higher the number, the higher the quality and file size. This defaults to a balanced value for compression and quality.</description>
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_NUMERATOR_NUMBER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_NUMERATOR_NUMBER</c></see></term>
	///			<description>The numerator of the fraction used to multiply the pts to convert it to seconds. This defaults to 1.</description>
	///		</item>
	///		<item>
	///			<term><see href="https://wiki.libsdl.org/SDL3_image/IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER"><c>IMG_PROP_ANIMATION_ENCODER_CREATE_TIMEBASE_DENOMINATOR_NUMBER</c></see></term>
	///			<description>The denominator of the fraction used to multiply the pts to convert it to seconds. This defaults to 1000.</description>
	///		</item>
	/// </list>
	/// </para>
	/// </remarks>
	/// <seealso href="https://wiki.libsdl.org/SDL3_image/IMG_CreateAnimationEncoderWithProperties">IMG_CreateAnimationEncoderWithProperties</seealso>
	[NativeImportFunction<Library>(CallConvs = [typeof(CallConvCdecl)])]
	internal unsafe static partial IMG_AnimationEncoder* IMG_CreateAnimationEncoderWithProperties(uint props);
}

#endif
