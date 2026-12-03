using Sdl3Sharp.Video;
using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Sdl3Sharp.Image;

/// <summary>
/// Represents the surface of a <see cref="AnimationFrame">single frame</see> of an <see cref="Sdl3Sharp.Image.Animation"/>
/// </summary>
/// <remarks>
/// <para>
/// Unlike regular <see cref="Surface"/>s, do <em>not</em> attempt to <see cref="Dispose">dispose</see> <see cref="AnimationSurface"/>s individually,
/// even if their associated <see cref="Animation"/> has already been disposed,
/// as their lifetime is entirely managed by the <see cref="Sdl3Sharp.Image.Animation"/> that they are associated with and they will be disposed automatically when the <see cref="Sdl3Sharp.Image.Animation"/> is disposed.
/// </para>
/// </remarks>
public sealed class AnimationSurface : Surface
{
	private Animation? mAnimation;

	internal unsafe AnimationSurface(Animation animation, SDL_Surface* surface, bool register) :
		base(surface, register)
	{
		mAnimation = animation;
	}

	/// <summary>
	/// Gets the <see cref="Animation"/> that this <see cref="AnimationSurface"/> is associated with
	/// </summary>
	/// <value>
	/// The <see cref="Animation"/> that this <see cref="AnimationSurface"/> is associated with, or <c><see langword="null"/></c> if the <see cref="Animation"/> has already been disposed
	/// </value>
	public Animation? Animation { [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)] get => mAnimation; }

	/// <summary>
	/// Gets a value indicating whether this <see cref="AnimationSurface"/> is still valid
	/// </summary>
	/// <value>
	/// A value indicating whether this <see cref="AnimationSurface"/> is still valid
	/// </value>
	/// <remarks>
	/// <para>
	/// An <see cref="AnimationSurface"/> will become invalid if the <see cref="Animation"/> that it is associated with has been disposed.
	/// In that case, the <see cref="AnimationSurface"/> should no longer be used.
	/// </para>
	/// <para>
	/// Do <em>not</em> attempt to <see cref="Dispose">dispose</see> <see cref="AnimationSurface"/>s individually, even if their associated <see cref="Animation"/> has already been disposed,
	/// as their lifetime is entirely managed by the <see cref="Sdl3Sharp.Image.Animation"/> that they are associated with and they will be disposed automatically when the <see cref="Sdl3Sharp.Image.Animation"/> is disposed.
	/// </para>
	/// </remarks>
	public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)] get { unsafe { return Pointer is not null; } } }

	private protected override unsafe void Destroy(SDL_Surface* surface)
	{
		// Don't destroy surfaces associated with an animation, as they're managed by the animation itself and will be destroyed when the animation is destroyed.
	}

	/// <summary>Don't dispose <see cref="AnimationSurface"/>s. Call <see cref="Animation.Dispose"/> instead.</summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
#pragma warning disable CS0809 // That's what we want (also, it's totally safe to virtually call this method, as it prevents calling the base Dispose method anyway)
	[Obsolete(
		$"Don't dispose {nameof(AnimationSurface)}s. Call {nameof(Animation.Dispose)} instead.",
		error: false // just a warning is good enough, as this method prevents calling the base Dispose method anyway
	)]
	protected override void Dispose(bool disposing, bool forget)
#pragma warning restore CS0809
	{
		// Don't dispose surfaces associated with an animation, as they're managed by the animation itself and will be disposed when the animation is disposed.
	}

	internal void DisposeFromAnimation()
	{
		mAnimation = null;
		base.Dispose(disposing: true, forget: true);
	}

	/// <summary>Use the <see cref="AnimationSurface(Animation, SDL_Surface*, bool)"/> constructor instead.</summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[OverloadResolutionPriority(-1)]
	[Obsolete(
		$"Use the {nameof(AnimationSurface)}({nameof(Animation)}, {nameof(SDL_Surface)}*, bool) constructor instead.",
		error: true
	)]
	internal new unsafe static bool TryGet(SDL_Surface* surface, [NotNullWhen(true)] out Surface? result)
	{
		result = null;
		return false;
	}

	/// <summary>Use the <see cref="AnimationSurface(Animation, SDL_Surface*, bool)"/> constructor instead.</summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[OverloadResolutionPriority(-1)]
	[Obsolete(
		$"Use the {nameof(AnimationSurface)}({nameof(Animation)}, {nameof(SDL_Surface)}*, bool) constructor instead.",
		error: true
	)]
	internal new unsafe static bool TryGetOrCreate(SDL_Surface* surface, [NotNullWhen(true)] out Surface? result)
	{
		result = null;
		return false;
	}
}
