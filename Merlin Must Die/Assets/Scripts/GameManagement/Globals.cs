using UnityEngine;
using System;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
public static class Globals
{
    public enum Direction
    {
        Up = 0,
        Right = 1,
        Down = 2,
        Left = 3,
    }


    /// <summary>
    /// Returns the angle in degrees a vector would be pointing in.
    /// </summary>
    public static float GetAngleInDegFromVec(Vector2 vector)
    {
        float angle = (float)(Math.Atan2(vector.y, vector.x) * 57.295); //convert from radians to degrees
        //Converts range from -180 to 180 to 0 to 360.
        if (angle < 0)
        {
            angle = 180 + (180 + angle);
        }
        return angle;
    }

    public static Direction DirFromAngle(float angle) {
        if (angle < 45 || angle > 315)
        {
            return Direction.Right;
        }
        else if (45 < angle && angle < 135)
        {
            return Direction.Up;
        }
        else if (135 < angle && angle < 225)
        {
            return Direction.Left;
        }
        else
        {
            return Direction.Down;
        }
    }

    /// <summary>
    /// Fades a text component in, waits for a time, then fades it out
    /// </summary>
    /// <param name="fadeInTime">The time it takes for the text component to fade in</param>
    /// <param name="lifeTime">The time the text component will stay on screen before it starts to fade out</param>
    /// <param name="fadeOutTime">The time it takes for the text component to fade out</param>
    /// <param name="i">The text component</param>
    /// <returns></returns>
    public static IEnumerator FadeInAndFadeOutText(float fadeInTime, float lifeTime, float fadeOutTime, TextMeshPro i)
    {
        yield return FadeTextToFullAlpha(fadeInTime, i);
        yield return new WaitForSeconds(lifeTime);
        yield return FadeTextToZeroAlpha(fadeOutTime, i);
    }

    public static IEnumerator FadeTextToFullAlpha(float t, TextMeshPro i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0.0f);
        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

    public static IEnumerator FadeTextToZeroAlpha(float t, TextMeshPro i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 1);
        while (i.color.a > 0.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a - (Time.deltaTime / t));
            yield return null;
        }
    }

    /// <summary>
    /// Fades a text component in, waits for a time, then fades it out
    /// </summary>
    /// <param name="fadeInTime">The time it takes for the text component to fade in</param>
    /// <param name="lifeTime">The time the text component will stay on screen before it starts to fade out</param>
    /// <param name="fadeOutTime">The time it takes for the text component to fade out</param>
    /// <param name="i">The text component</param>
    /// <returns></returns>
    public static IEnumerator FadeInAndFadeOutText(float fadeInTime, float lifeTime, float fadeOutTime, TextMeshProUGUI i)
    {
        yield return FadeTextToFullAlpha(fadeInTime, i);
        yield return new WaitForSeconds(lifeTime);
        yield return FadeTextToZeroAlpha(fadeOutTime, i);
    }

    public static IEnumerator FadeTextToFullAlpha(float t, TextMeshProUGUI i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0.0f);
        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

    public static IEnumerator FadeTextToZeroAlpha(float t, TextMeshProUGUI i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 1);
        while (i.color.a > 0.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a - (Time.deltaTime / t));
            yield return null;
        }
    }
}
