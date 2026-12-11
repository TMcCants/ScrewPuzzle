using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopTutorialTests:WorkshopRunTestIsolation
 {
  [UnityTest] public IEnumerator LessonFollowsActualActionsAndFinishesOnlyWhenReady()
  {
   PlayerPrefs.DeleteKey(WorkshopTutorial.PreferenceKey);WorkshopPolishTests.SetGameView(540,960);
   EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return null;yield return null;
   Time.timeScale=12;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var lesson=Object.FindFirstObjectByType<WorkshopTutorial>();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
   Assert.That(lesson.IsActive,Is.True);Assert.That(lesson.Step,Is.Zero);
   Assert.That(GameObject.Find("Guided Tutorial").activeInHierarchy,Is.True,"Lesson must not be hidden inside collapsible Help");
   WorkshopCarReplayTests.Capture("GuidedTutorialPhone");
   // Time passing, opening Help and tapping a blocked screw must not advance the lesson.
   yield return null;Assert.That(lesson.Step,Is.Zero);
   Rotate(input);Assert.That(lesson.Step,Is.EqualTo(1));
   input.ResetExperiment();Assert.That(lesson.Step,Is.Zero);Rotate(input);yield return null;
   Assert.That(lesson.Target,Is.Not.Null,"A visible matching screw must be highlighted");
   Assert.That(GameObject.Find("Tutorial Screw Highlight"),Is.Not.Null);WorkshopCarReplayTests.Capture("GuidedTutorialHighlight");
   Vector2 tap=input.View.WorldToScreenPoint(lesson.Target.transform.position);input.BeginPointer(tap);input.EndPointer(tap);yield return null;
   float deadline=Time.realtimeSinceStartup+8;while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
   yield return null;Assert.That(lesson.Step,Is.EqualTo(2));
   int attempts=0;while(puzzle.ClearedCount<3 && attempts++<12)yield return TakeMatching(input,puzzle);
   yield return null;Assert.That(lesson.Step,Is.EqualTo(3));Assert.That(lesson.IsActive,Is.True);Assert.That(WorkshopTutorial.HasFinished,Is.False);
   int removed=puzzle.RemovedCount,coins=WorkshopEconomy.Coins;bool won=WorkshopLevelProgress.IsCompleted("toy-shop-001");
   WorkshopCarReplayTests.Capture("GuidedTutorialReady");
   GameObject.Find("Tutorial Play").GetComponent<Button>().onClick.Invoke();
   Assert.That(lesson.IsActive,Is.False);Assert.That(WorkshopTutorial.HasFinished,Is.True);Assert.That(puzzle.RemovedCount,Is.EqualTo(removed));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(coins));Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.EqualTo(won));
   ThreeDBoardNavigation.OpenToyCar();yield return null;yield return null;Assert.That(Object.FindFirstObjectByType<WorkshopTutorial>().IsActive,Is.False);
   ThreeDBoardNavigation.OpenRadio();yield return null;yield return null;Assert.That(Object.FindFirstObjectByType<WorkshopTutorial>().IsActive,Is.False);
   yield return new ExitPlayMode();
  }
  [UnityTest] public IEnumerator OtherBoardsDoNotStartLessonAndSkipDoesNotGrantAnything()
  {
   PlayerPrefs.DeleteKey(WorkshopTutorial.PreferenceKey);EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyRobot);yield return new EnterPlayMode();yield return null;
   Assert.That(Object.FindFirstObjectByType<WorkshopTutorial>().IsActive,Is.False);Assert.That(WorkshopTutorial.HasFinished,Is.False);
   ThreeDBoardNavigation.OpenRadio();yield return null;yield return null;var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();string attempt=puzzle.AttemptId;
   int coins=WorkshopEconomy.Coins;bool won=WorkshopLevelProgress.IsCompleted("toy-shop-001");
   GameObject.Find("Skip Tutorial").GetComponent<Button>().onClick.Invoke();
   Assert.That(WorkshopTutorial.HasFinished,Is.True);Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(coins));Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.EqualTo(won));
   yield return new ExitPlayMode();
  }
  [UnityTest] public IEnumerator ReplayFromHowToPlayKeepsExistingRadioAttempt()
  {
   PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return null;yield return null;
   Time.timeScale=12;var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();yield return TakeMatching(Object.FindFirstObjectByType<Radio3DInteraction>(),puzzle);
   string attempt=puzzle.AttemptId;int removed=puzzle.RemovedCount,coins=WorkshopEconomy.Coins;
   ThreeDBoardNavigation.OpenHome();yield return null;yield return null;var home=Object.FindFirstObjectByType<WorkshopHomeBootstrap>();
   float until=Time.realtimeSinceStartup+15;while(home.IsStartupVisible && Time.realtimeSinceStartup<until)yield return null;
   home.ShowSettings();GameObject.Find("How To Play").GetComponent<Button>().onClick.Invoke();yield return null;
   GameObject.Find("Replay Guided Tutorial").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
   puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.RemovedCount,Is.EqualTo(removed));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(coins));Assert.That(Object.FindFirstObjectByType<WorkshopTutorial>().IsActive,Is.True);
   WorkshopCarReplayTests.Capture("GuidedTutorialTablet");
   GameObject.Find("Skip Tutorial").GetComponent<Button>().onClick.Invoke();yield return new ExitPlayMode();
  }
  private static void Rotate(Radio3DInteraction input)
  {
   Vector2 start=input.View.WorldToScreenPoint(input.Radio.position);input.BeginPointer(start);input.EndPointer(start+Vector2.right*Screen.width*.12f);
  }
  private static IEnumerator TakeMatching(Radio3DInteraction input,Radio3DPuzzle puzzle)
  {
   var target=input.FindHint();Assert.That(target,Is.Not.Null);Assert.That(puzzle.TryAdd(target),Is.True);
   float until=Time.realtimeSinceStartup+8;while(puzzle.IsBusy && Time.realtimeSinceStartup<until)yield return null;Assert.That(puzzle.IsBusy,Is.False);
  }
  [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
