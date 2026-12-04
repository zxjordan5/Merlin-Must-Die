using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "QuitToMenu", menuName = "MenuAction/QuitToMenu")]
public class QuitToMenu : MenuAction
{
    public override void Action()
    {
        GlobalSceneManager.Instance.ToMenu();
    }
}
