using InventorySystem.Items.MicroHID.Modules;
using System.Diagnostics.CodeAnalysis;

namespace CustomItemsAPI.Items;

/// <summary>
/// Custom <see cref="MicroHIDItem"/> base.
/// </summary>
public abstract class CustomMicroHIDBase : CustomItemBase
{
	/// <inheritdoc/>
	public override void Parse([NotNull] Item item)
	{
		base.Parse(item);
		if (item is not MicroHIDItem)
		{
			throw new ArgumentException("MicroHIDItem must not be null!");
		}
	}

	/// <summary>
	/// Called when this <paramref name="microHIDItem"/>'s <see cref="MicroHidPhase"/> changed.
	/// </summary>
	/// <param name="microHIDItem">The item.</param>
	/// <param name="phase">The micro hid phase.</param>
	public virtual void OnPhaseChanged(MicroHIDItem microHIDItem, MicroHidPhase phase)
	{
	}

	/// <summary>
	/// Called when this <paramref name="microHIDItem"/> is broken by <see cref="BrokenSyncModule"/>.
	/// </summary>
	/// <param name="microHIDItem">The item.</param>
	public virtual void OnBroken(MicroHIDItem microHIDItem)
	{
	}
}
