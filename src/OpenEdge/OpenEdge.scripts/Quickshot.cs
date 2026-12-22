namespace OpenEdge.scripts;

internal class Quickshot : InteruptTalk
{
	public Quickshot(MainWindow mw, TalkBaseClass homeTalk)
		: base(mw, homeTalk)
	{
		mw.changeMoodBy(-6);
		allText = mw.lr.getScript("quickshot");
		setFlag("FLAGT:quickshot", temp: true);
	}
}
