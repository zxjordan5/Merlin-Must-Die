using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "RetryLevel", menuName = "MenuAction/RetryLevel")]
public class RetryLevel : MenuAction
{
    public override void Action()
    {
        GlobalSceneManager.Instance.RetryLevel();
    }
}
