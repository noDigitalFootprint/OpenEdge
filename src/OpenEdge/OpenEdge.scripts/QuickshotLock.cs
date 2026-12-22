namespace OpenEdge.scripts;

internal class QuickshotLock : InteruptTalk
{
	public QuickshotLock(MainWindow mw, TalkBaseClass homeTalk)
		: base(mw, homeTalk)
	{
		allText = mw.lr.getScript("quickshotLock");
		setFlag("FLAGT:quickshot", temp: true);
	}
}
