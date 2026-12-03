using Sdl3Sharp.Input;
using Sdl3Sharp.Internal;
using Sdl3Sharp.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Sdl3Sharp.Image;

/// <summary>
/// Represents an animated image consisting of multiple <see cref="AnimationFrame"/>s
/// </summary>
public sealed partial class Animation : IReadOnlyList<AnimationFrame>, IDisposable
{
	private interface IUnsafeConstructorDispatch;

	private unsafe IMG_Animation* mAnimation;

	private AnimationFrame[]? mFrames = null;
	private SimpleSpinYieldLock mLock = new();

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	private unsafe Animation(IMG_Animation* animation)
	{
		mAnimation = animation;
	}

	/// <exception cref="SdlException">The <see cref="Animation"/> could not be created (check <see cref="Error.TryGet(out string?)"/> for more information)</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[return: NotNull]
	private unsafe static IMG_Animation* ValidateAnimation([NotNull] IMG_Animation* animation)
	{
		if (animation is null)
		{
			[DoesNotReturn]
			static void failCouldNotCreateAnimation() => throw new SdlException($"Could not create {nameof(Animation)}.");

			failCouldNotCreateAnimation();
		}

		return animation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	private unsafe static IMG_Animation* Load(string fileName)
	{
		using var fileNameUtf8 = NativeStrings.FromUtf16ToUtf8(fileName);
		return IMG_LoadAnimation(fileNameUtf8.Buffer);
	}

	/// <inheritdoc cref="ValidateAnimation(IMG_Animation*)"/>
	private unsafe Animation(string fileName, IUnsafeConstructorDispatch? _ = default) :
		this(ValidateAnimation(Load(fileName)))
	{ }

	/// <summary>
	/// Creates a new <see cref="Animation"/> by loading it from a specified file
	/// </summary>
	/// <param name="fileName">The path to the file to load the animation from</param>
	/// <remarks>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting animation when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	/// <inheritdoc cref="Animation(string, IUnsafeConstructorDispatch?)" />
	public Animation(string fileName) :
#pragma warning disable IDE0034
		this(fileName, default(IUnsafeConstructorDispatch?))
#pragma warning restore IDE0034
	{ }

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	private unsafe static IMG_Animation* LoadFromStream(Stream source, bool closeAfterwards)
	{
		try
		{
			return IMG_LoadAnimation_IO(source is not null ? source.Pointer : null, closeAfterwards);
		}
		finally
		{
			if (closeAfterwards)
			{
				source?.Dispose(close: false /* IMG_LoadAnimation_IO already closed the stream */);
			}
		}
	}

	/// <inheritdoc cref="ValidateAnimation(IMG_Animation*)"/>
	private unsafe Animation(Stream source, bool closeAfterwards, IUnsafeConstructorDispatch? _ = default) :
		this(ValidateAnimation(LoadFromStream(source, closeAfterwards)))
	{ }

	/// <summary>
	/// Creates a new <see cref="Animation"/> by loading it from a specified stream
	/// </summary>
	/// <param name="source">The stream to load the animation from</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="source"/> stream should be closed before this constructor returns (even in case of an error)</param>
	/// <remarks>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting animation when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	/// <inheritdoc cref="Animation(Stream, bool, IUnsafeConstructorDispatch?)"/>
	[OverloadResolutionPriority(1)]
	public Animation(Stream source, bool closeAfterwards = false) :
#pragma warning disable IDE0034
		this(source, closeAfterwards, default(IUnsafeConstructorDispatch?))
#pragma warning restore IDE0034
	{ }

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	private unsafe static IMG_Animation* LoadFromStream(Stream source, string? type, bool closeAfterwards)
	{
		using var typeUtf8 = NativeStrings.FromUtf16ToUtf8(type);
		try
		{
			return IMG_LoadAnimationTyped_IO(source is not null ? source.Pointer : null, closeAfterwards, typeUtf8.Buffer);
		}
		finally
		{
			if (closeAfterwards)
			{
				source?.Dispose(close: false /* IMG_LoadAnimationTyped_IO already closed the stream */);
			}
		}
	}

	/// <inheritdoc cref="ValidateAnimation(IMG_Animation*)"/>
	private unsafe Animation(Stream source, string? type, bool closeAfterwards, IUnsafeConstructorDispatch? _ = default) :
		this(ValidateAnimation(LoadFromStream(source, type, closeAfterwards)))
	{ }

	/// <summary>
	/// Creates a new <see cref="Animation"/> by loading it from a specified stream with a specified type
	/// </summary>
	/// <param name="source">The stream to load the animation from</param>
	/// <param name="type">The type of the animation specified as a file extension, e.g., <c>"GIF"</c>, etc. Can be <c><see langword="null"/></c> to auto-detect the type.</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="source"/> stream should be closed before this constructor returns (even in case of an error)</param>
	/// <remarks>
	/// <para>
	/// Even though this constructor accepts a file <paramref name="type"/>, SDL may still try other decoders that are capable of detecting file type from the contents of the image data, but may rely on the provided <paramref name="type"/> string for formats that it cannot auto-detect.
	/// If <paramref name="type"/> is <c><see langword="null"/></c>, SDL will rely solely on its ability to guess the format.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting animation when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	[OverloadResolutionPriority(0)]
	public Animation(Stream source, string? type = null, bool closeAfterwards = false) :
#pragma warning disable IDE0034
		this(source, type, closeAfterwards, default(IUnsafeConstructorDispatch?))
#pragma warning restore IDE0034
	{ }

	/// <summary>
	/// Gets the number of <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </summary>
	/// <value>
	/// The number of <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </value>
	public int Count
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		get
		{
			unsafe
			{
				if (mFrames is not null)
				{
					return mFrames.Length;
				}

				var animation = mAnimation;

				if (animation is null)
				{
					return 0;
				}

				return animation->Count;
			}
		}
	}

	/// <summary>
	/// Gets the <see cref="AnimationFrame"/> at the specified index in this <see cref="Animation"/>
	/// </summary>
	/// <param name="index">The index of the frame to retrieve</param>
	/// <returns>The <see cref="AnimationFrame"/> at the specified <paramref name="index"/></returns>
	/// <exception cref="ObjectDisposedException">This <see cref="Animation"/> has already been disposed</exception>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than <c>0</c> or greater than or equal to the value of <see cref="Count"/></exception>
	public AnimationFrame this[int index]
	{
		get
		{
			unsafe
			{
				[DoesNotReturn]
				static void failDisposed() => throw new ObjectDisposedException(nameof(Animation));

				[DoesNotReturn]
				static void failIndexOutOfRange() => throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative and less than the number of frames in the animation.");

				var animation = mAnimation;

				if (animation is null)
				{
					failDisposed();
				}

				if (index < 0 || index >= animation->Count)
				{
					failIndexOutOfRange();
				}

				if (mFrames is not null)
				{
					if (index >= mFrames.Length)
					{
						failIndexOutOfRange();
					}

					if (mFrames[index].Surface is null)
					{
						mLock.Enter(0);
						try
						{
							if (mFrames[index].Surface is null)
							{
								mFrames[index] = new(surface: new(this, animation->Frames[index], register: true), delay: animation->Delays[index]);
							}
						}
						finally
						{
							mLock.Exit(0);
						}
					}

					return mFrames[index];
				}

				mLock.Enter(0);
				try
				{
					mFrames ??= new AnimationFrame[animation->Count]; // no GC.AllocateUninitializedArray here, as we want the array elements to be zero-initialized (especially, the AnimationFrame.Surface property must be null at initialization)						

					mFrames[index] = new(surface: new(this, animation->Frames[index], register: true), delay: animation->Delays[index]);

					return mFrames[index];
				}
				finally
				{
					mLock.Exit(0);
				}
			}
		}
	}

	/// <summary>
	/// Gets the height of the <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </summary>
	/// <value>
	/// The height of the <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </value>
	public int Height
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		get
		{
			unsafe
			{
				var animation = mAnimation;

				if (animation is null)
				{
					return 0;
				}

				return animation->H;
			}
		}
	}

	/// <summary>
	/// Gets the width of the <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </summary>
	/// <value>
	/// The width of the <see cref="AnimationFrame"/>s in this <see cref="Animation"/>
	/// </value>
	public int Width
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		get
		{
			unsafe
			{
				var animation = mAnimation;

				if (animation is null)
				{
					return 0;
				}

				return animation->W;
			}
		}
	}

	/// <summary>
	/// Disposes this <see cref="Animation"/> and releases all resources associated with it
	/// </summary>
	/// <remarks>
	/// <para>
	/// Do not try to dispose individual <see cref="AnimationFrame"/>s of this <see cref="Animation"/>. They will be disposed automatically when this <see cref="Animation"/> is disposed.
	/// </para>
	/// </remarks>
	public void Dispose()
	{
		unsafe
		{
			if (mFrames is not null)
			{
				foreach (var frame in mFrames)
				{
					frame.Surface?.DisposeFromAnimation();
				}

				mFrames = null;
			}

			if (mAnimation is not null)
			{
				IMG_FreeAnimation(mAnimation);

				mAnimation = null;
			}
		}
	}

	/// <summary>
	/// Gets an <see cref="Enumerator"/> that enumerates the <see cref="AnimationFrame"/>s of this <see cref="Animation"/>
	/// </summary>
	/// <returns>An <see cref="Enumerator"/> that enumerates the <see cref="AnimationFrame"/>s of this <see cref="Animation"/></returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public Enumerator GetEnumerator() => new(this);

	/// <inheritdoc cref="GetEnumerator"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	IEnumerator<AnimationFrame> IEnumerable<AnimationFrame>.GetEnumerator() => new Enumerator(this);

	/// <inheritdoc cref="GetEnumerator"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	IEnumerator IEnumerable.GetEnumerator() => new Enumerator(this);

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Tries to create an animated <see cref="Cursor"/> from this <see cref="Animation"/>
	/// </summary>
	/// <param name="hotSpotX">The horizontal coordinate within the cursor's animation frames for the cursor's hot spot</param>
	/// <param name="hotSpotY">The vertical coordinate within the cursor's animation frames for the cursor's hot spot</param>
	/// <param name="cursor">The newly created, animated <see cref="Cursor"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the animated <see cref="Cursor"/> was successfully created; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TryCreateCursor(int hotSpotX, int hotSpotY, [NotNullWhen(true)] out Cursor? cursor)
	{
		unsafe
		{
			var cursorPtr = IMG_CreateAnimatedCursor(mAnimation, hotSpotX, hotSpotY);

			if (cursorPtr is null)
			{
				cursor = null;
				return false;
			}

			return Cursor.TryGetOrCreate(cursorPtr, out cursor);
		}
	}

	/// <summary>
	/// Tries to load an ANI animation from a specified stream into a new <see cref="Animation"/>
	/// </summary>
	/// <param name="source">The stream to load the ANI animation from</param>
	/// <param name="animation">The new created <see cref="Animation"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the ANI animation was successfully loaded; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// If you are certain that the stream definitely contains an ANI animation, you can use this method to skip SDL's file format auto-detection routines and directly load the animation as an ANI animation.
	/// </para>
	/// <para>
	/// It's generally recommended to use the auto-detection routines (e.g., the <see cref="Animation(Stream, bool)"/> constructor, or even the <see cref="Animation(Stream, string?, bool)"/> constructor with a specified type) instead of this method.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting <paramref name="animation"/> when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	public static bool TryLoadAni(Stream source, [NotNullWhen(true)] out Animation? animation)
	{
		unsafe
		{
			var animationPtr = IMG_LoadANIAnimation_IO(source is not null ? source.Pointer : null);

			if (animationPtr is null)
			{
				animation = null;
				return false;
			}

			animation = new(animationPtr);
			return true;
		}
	}

	/// <summary>
	/// Tries to load an APNG animation from a specified stream into a new <see cref="Animation"/>
	/// </summary>
	/// <param name="source">The stream to load the APNG animation from</param>
	/// <param name="animation">The new created <see cref="Animation"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the APNG animation was successfully loaded; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// If you are certain that the stream definitely contains an APNG animation, you can use this method to skip SDL's file format auto-detection routines and directly load the animation as an APNG animation.
	/// </para>
	/// <para>
	/// It's generally recommended to use the auto-detection routines (e.g., the <see cref="Animation(Stream, bool)"/> constructor, or even the <see cref="Animation(Stream, string?, bool)"/> constructor with a specified type) instead of this method.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting <paramref name="animation"/> when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	public static bool TryLoadApng(Stream source, [NotNullWhen(true)] out Animation? animation)
	{
		unsafe
		{
			var animationPtr = IMG_LoadAPNGAnimation_IO(source is not null ? source.Pointer : null);

			if (animationPtr is null)
			{
				animation = null;
				return false;
			}

			animation = new(animationPtr);
			return true;
		}
	}

	/// <summary>
	/// Tries to load an AVIF animation from a specified stream into a new <see cref="Animation"/>
	/// </summary>
	/// <param name="source">The stream to load the AVIF animation from</param>
	/// <param name="animation">The new created <see cref="Animation"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the AVIF animation was successfully loaded; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// If you are certain that the stream definitely contains an AVIF animation, you can use this method to skip SDL's file format auto-detection routines and directly load the animation as an AVIF animation.
	/// </para>
	/// <para>
	/// It's generally recommended to use the auto-detection routines (e.g., the <see cref="Animation(Stream, bool)"/> constructor, or even the <see cref="Animation(Stream, string?, bool)"/> constructor with a specified type) instead of this method.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting <paramref name="animation"/> when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	public static bool TryLoadAvif(Stream source, [NotNullWhen(true)] out Animation? animation)
	{
		unsafe
		{
			var animationPtr = IMG_LoadAVIFAnimation_IO(source is not null ? source.Pointer : null);

			if (animationPtr is null)
			{
				animation = null;
				return false;
			}

			animation = new(animationPtr);
			return true;
		}
	}

#endif

	/// <summary>
	/// Tries to load an GIF animation from a specified stream into a new <see cref="Animation"/>
	/// </summary>
	/// <param name="source">The stream to load the GIF animation from</param>
	/// <param name="animation">The new created <see cref="Animation"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the GIF animation was successfully loaded; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// If you are certain that the stream definitely contains a GIF animation, you can use this method to skip SDL's file format auto-detection routines and directly load the animation as a GIF animation.
	/// </para>
	/// <para>
	/// It's generally recommended to use the auto-detection routines (e.g., the <see cref="Animation(Stream, bool)"/> constructor, or even the <see cref="Animation(Stream, string?, bool)"/> constructor with a specified type) instead of this method.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting <paramref name="animation"/> when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	public static bool TryLoadGif(Stream source, [NotNullWhen(true)] out Animation? animation)
	{
		unsafe
		{
			var animationPtr = IMG_LoadGIFAnimation_IO(source is not null ? source.Pointer : null);

			if (animationPtr is null)
			{
				animation = null;
				return false;
			}

			animation = new(animationPtr);
			return true;
		}
	}

	/// <summary>
	/// Tries to load an WEBP animation from a specified stream into a new <see cref="Animation"/>
	/// </summary>
	/// <param name="source">The stream to load the WEBP animation from</param>
	/// <param name="animation">The new created <see cref="Animation"/>, if this method returns <c><see langword="true"/></c>; otherwise, <c><see langword="null"/></c></param>
	/// <returns><c><see langword="true"/></c>, if the WEBP animation was successfully loaded; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// If you are certain that the stream definitely contains a WEBP animation, you can use this method to skip SDL's file format auto-detection routines and directly load the animation as a WEBP animation.
	/// </para>
	/// <para>
	/// It's generally recommended to use the auto-detection routines (e.g., the <see cref="Animation(Stream, bool)"/> constructor, or even the <see cref="Animation(Stream, string?, bool)"/> constructor with a specified type) instead of this method.
	/// </para>
	/// <para>
	/// Remember to <see cref="Dispose()">dispose</see> of the resulting <paramref name="animation"/> when you are done with it. Not doing so will result in a memory leak.
	/// </para>
	/// </remarks>
	public static bool TryLoadWebp(Stream source, [NotNullWhen(true)] out Animation? animation)
	{
		unsafe
		{
			var animationPtr = IMG_LoadWEBPAnimation_IO(source is not null ? source.Pointer : null);

			if (animationPtr is null)
			{
				animation = null;
				return false;
			}

			animation = new(animationPtr);
			return true;
		}
	}

#if SDL_IMAGE3_4_0_OR_GREATER

	/// <summary>
	/// Tries to save this <see cref="Animation"/> into a specified file
	/// </summary>
	/// <param name="fileName">The path of the file to save the animation to</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// The file format to save this <see cref="Animation"/> as will be deduced from the file extension of the specified <paramref name="fileName"/>.
	/// </para>
	/// <para>
	/// For formats that accept a quality, a default quality of <c>90</c> will be used.
	/// </para>
	/// </remarks>
	public bool TrySave(string fileName)
	{
		unsafe
		{
			using var fileNameUtf8 = NativeStrings.FromUtf16ToUtf8(fileName);
			return IMG_SaveAnimation(mAnimation, fileNameUtf8.Buffer);
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> into a specified stream with a specified type
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="type">The type to save the animation as specified as a file extension, e.g., <c>"GIF"</c>, etc.</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	/// <remarks>
	/// <para>
	/// The file format to save this <see cref="Animation"/> as is specified by the <paramref name="type"/> parameter.
	/// </para>
	/// <para>
	/// For formats that accept a quality, a default quality of <c>90</c> will be used.
	/// </para>
	/// </remarks>
	public bool TrySave(Stream destination, string type, bool closeAfterwards = false)
	{
		unsafe
		{
			using var typeUtf8 = NativeStrings.FromUtf16ToUtf8(type);

			try
			{
				return IMG_SaveAnimationTyped_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards, typeUtf8.Buffer);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveAnimationTyped_IO already closed the stream */);
				}
			}
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> as an ANI animation into a specified stream
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TrySaveAni(Stream destination, bool closeAfterwards = false)
	{
		unsafe
		{
			try
			{
				return IMG_SaveANIAnimation_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveANIAnimation_IO already closed the stream */);
				}
			}
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> as an APNG animation into a specified stream
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TrySaveApng(Stream destination, bool closeAfterwards = false)
	{
		unsafe
		{
			try
			{
				return IMG_SaveAPNGAnimation_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveAPNGAnimation_IO already closed the stream */);
				}
			}
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> as an ANI animation into a specified stream
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="quality">The quality to save the animation with, ranging between <c>0</c> (lowest quality) and <c>100</c> (highest quality)</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TrySaveAvif(Stream destination, int quality, bool closeAfterwards = false)
	{
		unsafe
		{
			try
			{
				return IMG_SaveAVIFAnimation_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards, quality);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveAVIFAnimation_IO already closed the stream */);
				}
			}
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> as an GIF animation into a specified stream
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TrySaveGif(Stream destination, bool closeAfterwards = false)
	{
		unsafe
		{
			try
			{
				return IMG_SaveGIFAnimation_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveGIFAnimation_IO already closed the stream */);
				}
			}
		}
	}

	/// <summary>
	/// Tries to save this <see cref="Animation"/> as an WEBP animation into a specified stream
	/// </summary>
	/// <param name="destination">The stream to save the animation to</param>
	/// <param name="quality">The quality to save the animation with, ranging between <c>0</c> (lowest quality, smallest file size, fastest) and <c>100</c> (highest quality, largest file size, slowest)</param>
	/// <param name="closeAfterwards">A value indicating whether the <paramref name="destination"/> stream should be closed before this method returns (even in case of an error)</param>
	/// <returns><c><see langword="true"/></c>, if the animation was successfully saved; otherwise, <c><see langword="false"/></c> (check <see cref="Error.TryGet(out string?)"/> for more information)</returns>
	public bool TrySaveWebp(Stream destination, float quality, bool closeAfterwards = false)
	{
		unsafe
		{
			try
			{
				return IMG_SaveWEBPAnimation_IO(mAnimation, destination is not null ? destination.Pointer : null, closeAfterwards, quality);
			}
			finally
			{
				if (closeAfterwards)
				{
					destination?.Dispose(close: false /* IMG_SaveWEBPAnimation_IO already closed the stream */);
				}
			}
		}
	}

#endif
}
