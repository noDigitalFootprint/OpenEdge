using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using OpenEdge.helper;

namespace OpenEdge;

public partial class WriteTask : Page, IComponentConnector
{
	private string activeSentence = "";

	private int repeatAmount = 4;

	private int pointerX;

	private int pointerY;

	private ImageTagger imgTagger;

	private HomeworkScreen hwScreen;

	private Voc voc;

	private LineReader lr;

	public WriteTask(HomeworkScreen hwScreen, Page1 p1)
	{
		imgTagger = p1.imageTagger;
		voc = new Voc(p1.strokePage);
		lr = new LineReader(voc.mw);
		this.hwScreen = hwScreen;
		InitializeComponent();
		pickSentence();
		repeatAmount = hwScreen.activeTask.amount;
		createTextBlocks();
		base.Loaded += WriteTask_Loaded;
	}

	private void pickSentence()
	{
		textBox.Focus();
		activeSentence = lr.getVocab("writeTask");
	}

	private void createTextBlocks()
	{
		for (int i = 0; i < repeatAmount; i++)
		{
			TextBlock element = new TextBlock
			{
				FontFamily = new FontFamily("Times New Roman"),
				FontWeight = FontWeights.Bold,
				Margin = new Thickness(2.0, -2.0, 2.0, -2.0)
			};
			textStack.Children.Add(element);
		}
	}

	private void WriteTask_Loaded(object sender, RoutedEventArgs e)
	{
		firstSentence.Text = activeSentence;
		textStack.Rows = 20;
		setNewMedia();
		Task.Run((Action)keepSettingNewMedia);
	}

	private readonly Random mediaRandom = new Random();

	private void setNewMedia()
	{
		Uri source;
		if (lr.talkBaseClass.tags == "")
		{
			// Build a local list. This used to assign imgTagger.images to a local and then
			// AddRange the videos onto it, which appended every video into the tagger's own
			// shared images list on each tick, growing it without bound.
			List<string> candidates = new List<string>(imgTagger.images);
			candidates.AddRange(imgTagger.videos);
			if (candidates.Count == 0)
			{
				return;
			}
			source = new Uri(RuntimePaths.ResolveRuntimePath(candidates[mediaRandom.Next(candidates.Count)]));
		}
		else
		{
			// Resolved once: this called allTaggedWith twice, and indexed with Count - 1, which
			// threw on an empty result and could never pick the last entry.
			List<string> tagged = imgTagger.allTaggedWith(lr.talkBaseClass.tags);
			if (tagged == null || tagged.Count == 0)
			{
				return;
			}
			source = new Uri(tagged[mediaRandom.Next(tagged.Count)]);
		}
		focussedBg.Source = source;
		blurredBg.Source = source;
		mediaElement_OnMediaEnded(null, null);
	}

	private void keepSettingNewMedia()
	{
		// Was direct recursion after a Thread.Sleep, so every tick added a stack frame and held
		// a thread pool thread for the whole wait. An exception also killed the rotation for the
		// rest of the session without surfacing anywhere.
		try
		{
			base.Dispatcher.Invoke(setNewMedia);
		}
		catch (Exception ex)
		{
			SessionTraceLogger.Error("write-task", "could not set background media, continuing", ex);
		}
		Task.Delay(10000 + mediaRandom.Next(100000)).ContinueWith(delegate
		{
			keepSettingNewMedia();
		});
	}

	private void mediaElement_OnMediaEnded(object sender, RoutedEventArgs e)
	{
		focussedBg.Position = new TimeSpan(0L);
		focussedBg.Play();
		blurredBg.Position = new TimeSpan(0L);
		blurredBg.Play();
	}

	private void showTaskClick(object sender, RoutedEventArgs e)
	{
		hwScreen.playClickSound();
		base.NavigationService.GoBack();
	}

	private void textBox_KeyUp(object sender, KeyEventArgs e)
	{
		textBox.Focus();
		string text = textBox.Text;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.Last().ToString().ToLower() == activeSentence[pointerX].ToString().ToLower())
		{
			TextBlock obj = (TextBlock)textStack.Children[pointerY + 1];
			pointerX++;
			obj.Text = activeSentence.Remove(pointerX);
			if (pointerX >= activeSentence.Length)
			{
				pointerX = 0;
				pointerY++;
				if (pointerY == 40)
				{
					textStack.Rows = 38;
				}
				hwScreen.activeTask.changeAmount(-1);
				if (pointerY >= repeatAmount)
				{
					base.NavigationService.GoBack();
				}
			}
		}
		textBox.Text = "";
	}

	private void textBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		textBox.Focus();
	}
}
