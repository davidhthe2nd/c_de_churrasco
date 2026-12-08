using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

static class TextImporter
{
    const string conversationsUrl = "https://docs.google.com/spreadsheets/d/1y5QantOKoxGgcWpjrA25BwCnbtqMzTwcCupwBbCxovY/export?format=tsv&gid=0";
    const string uiUrl = "https://docs.google.com/spreadsheets/d/1y5QantOKoxGgcWpjrA25BwCnbtqMzTwcCupwBbCxovY/export?format=tsv&gid=630833974";
    [MenuItem("Jam/Pull Text")]
    //Getting the conversations and UI from my Gsheets
    static void PullAll()
    {
        Pull(conversationsUrl, "Assets/Text/conversations.txt");
        Pull(uiUrl, "Assets/Text/ui.txt");
    }

    static void Pull(string url, string path)
    {
        var request = UnityWebRequest.Get(url);
        var operation = request.SendWebRequest();

        //Making sure we wait for the operation to finish running in case it takes time
        operation.completed += _ =>
            {

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"Couldn't download {path}: {request.error}");
                    request.Dispose();
                    return;
                }

                string text = request.downloadHandler.text;
                //Checking if the directory exists, then writing the text from the gsheets into Unity txt files
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, text);

                request.Dispose();

                AssetDatabase.Refresh();
                int lineCount = text.Split('\n').Length;
                Debug.Log($"Pulled {lineCount} lines into {path}");
            };
    }
}
