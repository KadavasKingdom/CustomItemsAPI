using System.Diagnostics.CodeAnalysis;
using JailbirdItemBase = InventorySystem.Items.Jailbird.JailbirdItem;

namespace CustomItemsAPI;

/// <summary>
/// Override class for <see cref="JailbirdItemBase"/>.
/// </summary>
public class JailbirdItemOverride : BaseOverride<JailbirdItemBase>
{
	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._meleeDelay"/>.
	/// </summary>
	public MathValueFloat MeleeDelay { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._meleeCooldown"/>.
	/// </summary>
	public MathValueFloat MeleeCooldown { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeDuration"/>.
	/// </summary>
	public MathValueFloat ChargeDuration { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeReadyTime"/>.
	/// </summary>
	public MathValueFloat ChargeReadyTime { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeMovementSpeedMultiplier"/>.
	/// </summary>
	public MathValueFloat ChargeMovementSpeedMultiplier { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeMovementSpeedLimiter"/>.
	/// </summary>
	public MathValueFloat ChargeMovementSpeedLimiter { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeCancelVelocitySqr"/>.
	/// </summary>
	public MathValueFloat ChargeCancelVelocitySqr { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeAutoengageTime"/>.
	/// </summary>
	public MathValueFloat ChargeAutoengageTime { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._chargeDetectionDelay"/>.
	/// </summary>
	public MathValueFloat ChargeDetectionDelay { get; set; } = new();

	/// <summary>
	/// Gets or sets the changes for <see cref="JailbirdItemBase._brokenRemoveTime"/>.
	/// </summary>
	public MathValueFloat BrokenRemoveTime { get; set; } = new();

	/// <summary>
	/// Gets or sets the how much damage should the melee attack deal.
	/// </summary>
	public MathValueFloat DamageMelee { get; set; } = new();

	/// <summary>
	/// Gets or sets the how much damage should the charge attack deal.
	/// </summary>
	public MathValueFloat DamageCharge { get; set; } = new();

	/// <summary>
	/// Gets or sets the how long in seconds the 'concussed' effect is applied for on attacked targets.
	/// </summary>
	public MathValueFloat ConcussionDuration { get; set; } = new();

	/// <summary>
	/// Gets or sets the how long in seconds the 'flashed' effect is applied for on attacked targets.
	/// </summary>
	public MathValueFloat FlashedDuration { get; set; } = new();

	/// <inheritdoc/>
	public override void Apply([NotNull] ref JailbirdItemBase classToOverride)
	{
		DamageMelee.MathCalculation(ref classToOverride.MeleeDamage);
		DamageCharge.MathCalculation(ref classToOverride._chargeDamage);
		ConcussionDuration.MathCalculation(ref classToOverride._concussionDuration);
		FlashedDuration.MathCalculation(ref classToOverride._flashedDuration);
		MeleeDelay.MathCalculation(ref classToOverride._meleeDelay);
		MeleeCooldown.MathCalculation(ref classToOverride._meleeCooldown);
		ChargeDuration.MathCalculation(ref classToOverride._chargeDuration);
		ChargeReadyTime.MathCalculation(ref classToOverride._chargeReadyTime);
		ChargeMovementSpeedMultiplier.MathCalculation(ref classToOverride._chargeMovementSpeedMultiplier);
		ChargeMovementSpeedLimiter.MathCalculation(ref classToOverride._chargeMovementSpeedLimiter);
		ChargeCancelVelocitySqr.MathCalculation(ref classToOverride._chargeCancelVelocitySqr);
		ChargeAutoengageTime.MathCalculation(ref classToOverride._chargeAutoengageTime);
		ChargeDetectionDelay.MathCalculation(ref classToOverride._chargeDetectionDelay);
		BrokenRemoveTime.MathCalculation(ref classToOverride._brokenRemoveTime);
	}
}
