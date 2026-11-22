using UnityEngine;

// Лист (ScriptableObject): Assets > Create > Game > Mail Data
[CreateAssetMenu(fileName = "NewMail", menuName = "Game/Mail Data")]
public class MailData : ScriptableObject
{
    public string id;
    public string title;
    public string sender;
    [TextArea(6, 20)] public string body;
}
