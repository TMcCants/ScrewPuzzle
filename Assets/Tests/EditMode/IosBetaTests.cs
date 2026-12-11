#if UNITY_IOS
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class IosBetaTests
    {
        [UnityTest]
        public IEnumerator LocalBetaHidesUnsupportedFlowsAndKeepsDeviceProfile()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
            yield return new EnterPlayMode();
            var home = Object.FindFirstObjectByType<WorkshopHomeBootstrap>();
            float deadline = Time.realtimeSinceStartup + 20;
            while(home.IsStartupVisible && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(home.IsStartupVisible, Is.False);
            Assert.That(GameObject.Find("Open Store"), Is.Null);
            Assert.That(WorkshopAccountSession.Instance.Supported, Is.False);
            Assert.That(Object.FindFirstObjectByType<WorkshopBilling>(), Is.Null);
            Assert.That(GameObject.Find("Home Note").GetComponent<Text>().text, Does.Contain("saves on this device"));

            home.ShowSettings();
            Assert.That(GameObject.Find("Settings Cloud Save"), Is.Null);
            GameObject.Find("Settings Device Save").GetComponent<Button>().onClick.Invoke();
            Assert.That(GameObject.Find("Device Save Notice").GetComponent<Text>().text, Does.Contain("Deleting the app"));
            home.ShowStore();
            Assert.That(GameObject.Find("Store Restore"), Is.Null);
            home.ShowAccount();
            Assert.That(GameObject.Find("Connect Google"), Is.Null);

            string original = WorkshopPlayerProfile.Nickname;
            home.ShowProfile();
            Assert.That(GameObject.Find("Open Google Account"), Is.Null);
            GameObject.Find("Nickname Input").GetComponent<InputField>().text = "iPhone Tester";
            GameObject.Find("Save Nickname").GetComponent<Button>().onClick.Invoke();
            Assert.That(WorkshopPlayerProfile.Nickname, Is.EqualTo("iPhone Tester"));
            WorkshopPlayerProfile.SaveName(original);
            yield return new ExitPlayMode();
        }
    }
}
#endif
