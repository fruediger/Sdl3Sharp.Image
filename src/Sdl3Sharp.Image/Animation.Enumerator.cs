using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Sdl3Sharp.Image;

partial class Animation
{
	/// <summary>
	/// Enumerates the <see cref="AnimationFrame"/>s of an <see cref="Animation"/>
	/// </summary>
	/// <param name="animation">The <see cref="Animation"/> to enumerate</param>
	[StructLayout(LayoutKind.Sequential)]
	[method: MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public struct Enumerator(Animation animation) : IEnumerator<AnimationFrame>
	{
		private readonly Animation mAnimation = animation;
		private AnimationFrame mCurrent;
		private int mIndex = 0;

		/// <inheritdoc/>
		public readonly AnimationFrame Current { [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)] get => mCurrent; }

		/// <inheritdoc/>
		readonly object IEnumerator.Current { [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)] get => Current; }

		/// <inheritdoc/>
		/// <exception cref="InvalidOperationException">The underlying <see cref="Animation"/> is invalid (<c><see langword="null"/></c>)</exception>
		/// <exception cref="ObjectDisposedException">The underlying <see cref="Animation"/> has already been disposed</exception>
		public bool MoveNext()
		{
			unsafe
			{
				if (mAnimation is null)
				{
					[DoesNotReturn]
					static void failInvalidAnimation() => throw new InvalidOperationException($"The underlying {nameof(Animation)} is invalid (null).");

					failInvalidAnimation();
				}

				var animation = mAnimation.mAnimation;

				if (animation is null)
				{
					[DoesNotReturn]
					static void failDisposed() => throw new ObjectDisposedException(nameof(Animation), $"The underlying {nameof(Animation)} has been disposed.");

					failDisposed();
				}

				if (mIndex < 0 || mIndex >= animation->Count)
				{
					mCurrent = default;
					return false;
				}

				if (mAnimation.mFrames is not null)
				{
					if (mIndex >= mAnimation.mFrames.Length)
					{
						mCurrent = default;
						return false;
					}

					if (mAnimation.mFrames[mIndex].Surface is null)
					{
						mAnimation.mLock.Enter(0);
						try
						{
							if (mAnimation.mFrames[mIndex].Surface is null)
							{
								mAnimation.mFrames[mIndex] = new(surface: new(mAnimation, animation->Frames[mIndex], register: true), delay: animation->Delays[mIndex]);
							}
						}
						finally
						{
							mAnimation.mLock.Exit(0);
						}
					}

					mCurrent = mAnimation.mFrames[mIndex++];
					return true;
				}

				mAnimation.mLock.Enter(0);
				try
				{
					mAnimation.mFrames ??= new AnimationFrame[animation->Count]; // no GC.AllocateUninitializedArray here, as we want the array elements to be zero-initialized (especially, the AnimationFrame.Surface property must be null at initialization)

					mAnimation.mFrames[mIndex] = new(surface: new(mAnimation, animation->Frames[mIndex], register: true), delay: animation->Delays[mIndex]);

					mCurrent = mAnimation.mFrames[mIndex++];
					return true;
				}
				finally
				{
					mAnimation.mLock.Exit(0);
				}
			}
		}

		/// <inheritdoc/>
		public void Reset() { mIndex = 0; }

		/// <inheritdoc/>
		readonly void IDisposable.Dispose() { }
	}
}
