namespace OpenEdge.scripts;

internal class QuickshotTaunt : TalkBaseClass
{
	public QuickshotTaunt(MainWindow mw)
		: base(mw)
	{
		allText = mw.lr.getScript("quickshotTaunt");
	}
}
