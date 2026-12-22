namespace OpenEdge;

/// <summary>
/// What a single finish did to the quickshot tag.
/// </summary>
public enum QuickshotFinishOutcome
{
	/// <summary>No stroking was measured, so there is nothing to judge.</summary>
	NotMeasured,

	/// <summary>They lasted. No strike.</summary>
	Lasted,

	/// <summary>Too quick, strike recorded, still below the threshold (or already tagged).</summary>
	Strike,

	/// <summary>
	/// At the threshold, but they have denied being a quickshot and had not used that up yet.
	/// The count restarts and the denial is spent; the tag does not land this time.
	/// </summary>
	ReprieveSpent,

	/// <summary>At the threshold with no reprieve left: the tag is earned.</summary>
	TagEarned
}

/// <summary>
/// The rules behind the quickshot tag, kept free of any session or UI state so they can be
/// reasoned about and tested on their own. MainWindow supplies the measurements and carries out
/// whatever the outcome implies; nothing here reads or writes game state.
/// </summary>
public static class QuickshotPolicy
{
	/// <summary>A permitted finish quicker than this many seconds of stroking is a strike.</summary>
	public const int SecondsToLast = 150;

	/// <summary>...and so is one reached with fewer edges than this.</summary>
	public const int EdgesToLast = 2;

	/// <summary>Cumming without permission is more damning, so the bar is higher.</summary>
	public const int IllegalSecondsToLast = 240;

	/// <summary>Edge bar for a finish without permission.</summary>
	public const int IllegalEdgesToLast = 3;

	/// <summary>Strikes needed before the tag sticks.</summary>
	public const int StrikesToTag = 3;

	/// <summary>
	/// Whether this finish had no stamina behind it. Either measure failing is enough: a user can
	/// fail by tipping over quickly, or by getting there having barely edged at all.
	/// </summary>
	public static bool IsTooQuick(bool illegal, int secondsLasted, int edgesDone)
	{
		int secondsNeeded = (illegal ? IllegalSecondsToLast : SecondsToLast);
		int edgesNeeded = (illegal ? IllegalEdgesToLast : EdgesToLast);
		return secondsLasted < secondsNeeded || edgesDone < edgesNeeded;
	}

	/// <summary>
	/// Decides what a finish means for the tag.
	/// </summary>
	/// <param name="illegal">They came without permission.</param>
	/// <param name="strokingMeasured">
	/// False when no stroking happened this session, which is what keeps a retroactive confession
	/// about an already-finished session from being judged against a clock that just started.
	/// </param>
	/// <param name="strikesAfter">The strike count to store; unchanged input value when nothing is recorded.</param>
	public static QuickshotFinishOutcome Evaluate(
		bool illegal,
		bool strokingMeasured,
		int secondsLasted,
		int edgesDone,
		int strikesBefore,
		bool alreadyTagged,
		bool hasDeclined,
		bool denialAlreadySpent,
		out int strikesAfter)
	{
		strikesAfter = strikesBefore;
		if (!strokingMeasured)
		{
			return QuickshotFinishOutcome.NotMeasured;
		}
		if (!IsTooQuick(illegal, secondsLasted, edgesDone))
		{
			return QuickshotFinishOutcome.Lasted;
		}
		strikesAfter = strikesBefore + 1;
		if (alreadyTagged || strikesAfter < StrikesToTag)
		{
			return QuickshotFinishOutcome.Strike;
		}
		if (hasDeclined && !denialAlreadySpent)
		{
			// Saying "I'm not a quickshot", in the menu or in dialogue, buys one reprieve and
			// nothing more. The count restarts, and next time the label sticks regardless.
			strikesAfter = 0;
			return QuickshotFinishOutcome.ReprieveSpent;
		}
		return QuickshotFinishOutcome.TagEarned;
	}
}
