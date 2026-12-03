using Sdl3Sharp.Internal;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Sdl3Sharp.Image;

/// <summary>
/// Represents a single frame of an <see cref="Animation"/>
/// </summary>
/// <param name="surface">The surface associated with this <see cref="AnimationFrame"/></param>
/// <param name="delay">The delay that the <paramref name="surface"/> should be displayed for, in milliseconds</param>
[DebuggerDisplay($"{{{nameof(DebuggerDisplay)},nq}}")]
[StructLayout(LayoutKind.Sequential)]
[method: MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization), SetsRequiredMembers]
public readonly struct AnimationFrame(AnimationSurface surface, int delay) :
	IEquatable<AnimationFrame>, IFormattable, ISpanFormattable, IEqualityOperators<AnimationFrame, AnimationFrame, bool>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly string DebuggerDisplay => ToString(formatProvider: CultureInfo.InvariantCulture);

	private readonly AnimationSurface mSurface = surface;
	private readonly int mDelay = delay;

	/// <summary>
	/// Gets or initializes the surface associated with this <see cref="AnimationFrame"/>
	/// </summary>
	/// <value>
	/// The surface associated with this <see cref="AnimationFrame"/>
	/// </value>
#pragma warning disable CS8618 // The property is already marked as `required`
	public required readonly AnimationSurface Surface
#pragma warning restore CS8618
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		get => mSurface;

		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		init => mSurface = value;
	}

	/// <summary>
	/// Gets or initializes the delay that the <see cref="Surface"/> associated with this <see cref="AnimationFrame"/> should be displayed for
	/// </summary>
	/// <value>
	/// The delay that the <see cref="Surface"/> associated with this <see cref="AnimationFrame"/> should be displayed for, in milliseconds
	/// </value>
	public required readonly int Delay
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		get => mDelay;

		[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
		init => mDelay = value;
	}

	/// <summary>
	/// Deconstructs this <see cref="AnimationFrame"/> into the surface associated with it and the delay that the surface should be displayed for
	/// </summary>
	/// <param name="surface">The surface associated with this <see cref="AnimationFrame"/></param>
	/// <param name="delay">The delay that the <paramref name="surface"/> should be displayed for, in milliseconds</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public readonly void Deconstruct(out AnimationSurface surface, out int delay)
	{
		surface = mSurface;
		delay = mDelay;
	}

	/// <inheritdoc/>
	public readonly override bool Equals([NotNullWhen(true)] object? obj) => obj is AnimationFrame other && Equals(other);

	/// <inheritdoc/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public readonly bool Equals(AnimationFrame other)
		=> ReferenceEquals(mSurface, other.mSurface)
		&& mDelay == other.mDelay;

	/// <inheritdoc/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public readonly override int GetHashCode() => HashCode.Combine(
		RuntimeHelpers.GetHashCode(mSurface),
		mDelay
	);

	/// <inheritdoc/>
	public readonly override string ToString() => ToString(format: default, formatProvider: default);

	/// <inheritdoc cref="IFormattable.ToString(string?, IFormatProvider?)"/>
	public readonly string ToString(IFormatProvider? formatProvider) => ToString(format: default, formatProvider);

	/// <inheritdoc cref="IFormattable.ToString(string?, IFormatProvider?)"/>
	public readonly string ToString(string? format) => ToString(format, formatProvider: default);

	/// <inheritdoc/>
	public readonly string ToString(string? format, IFormatProvider? formatProvider)
		=> $"{{ {nameof(Surface)}: {(mSurface is not null ? "{ ... }" : "null")}, {
			nameof(Delay)}: {mDelay.ToString(format, formatProvider)} }}";

	/// <inheritdoc/>
	public readonly bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = default)
	{
		charsWritten = 0;

		return SpanFormat.TryWrite($"{{ {nameof(Surface)}: ", ref destination, ref charsWritten)
			&& SpanFormat.TryWrite(mSurface is not null ? "{ ... }" : "null", ref destination, ref charsWritten)
			&& SpanFormat.TryWrite($", {nameof(Delay)}: ", ref destination, ref charsWritten)
			&& SpanFormat.TryWrite(mDelay, ref destination, ref charsWritten, format, provider)
			&& SpanFormat.TryWrite(" }", ref destination, ref charsWritten);
	}

	/// <inheritdoc/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool operator ==(AnimationFrame left, AnimationFrame right) => left.Equals(right);

	/// <inheritdoc/>
	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool operator !=(AnimationFrame left, AnimationFrame right) => !(left == right);
}
