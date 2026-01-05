using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Mirror;
public class ShareButton : MonoBehaviour
{

	private string shareMessage;
	[Header("Fill This With Fa Message")]
	[SerializeField] private string shareMessageFa;
	[SerializeField] private string subject;
	public void ShareRoomCode()
	{
		shareMessage = string.Empty;
		if (NetworkClient.localPlayer.GetComponent<LobbyHandler>().MatchID == string.Empty) return;
		shareMessage += shareMessageFa + "\n";
		shareMessage += NetworkClient.localPlayer.GetComponent<LobbyHandler>().MatchID;
		StartCoroutine(TakeScreenshotAndShare());

	}
	private IEnumerator TakeScreenshotAndShare()
	{
		yield return new WaitForEndOfFrame();

		Texture2D ss = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
		ss.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
		ss.Apply();

		string filePath = Path.Combine(Application.temporaryCachePath, "shared img.png");
		File.WriteAllBytes(filePath, ss.EncodeToPNG());

		// To avoid memory leaks
		Destroy(ss);

		new NativeShare().AddFile(filePath)
			.SetSubject(subject).SetText(shareMessage).SetCallback((result, shareTarget) => Debug.Log("Share result: " + result + ", selected app: " + shareTarget))
			.Share();
	}
}
