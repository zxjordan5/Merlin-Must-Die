using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MainMenuVideo : MonoBehaviour
{
    [SerializeField] private RawImage _videoTexture;
    [SerializeField] private VideoPlayer _videoPlayer;
    private bool _videoEnded = false;
    private bool _videoOff = false;
    private float _fadeTimer = 0;
    [SerializeField] private float _videoFadeTime = 3;
    
    private float _videoDuration;
    void Awake()
    {
        if (GameManager.GameStarted)
        {
            _videoTexture.enabled = false;
        }

        if(_videoPlayer == null)
        {
            _videoPlayer = GetComponent<VideoPlayer>();
        }

        _videoDuration = (float)_videoPlayer.clip.length / _videoPlayer.playbackSpeed;
        StartCoroutine("HideVideo", _videoDuration);
    }

    private void Update()
    {
        if (_videoEnded && !_videoOff)
        {
            _fadeTimer += Time.deltaTime;
            Color newColor = _videoTexture.color;
            newColor.a = 1 - (_fadeTimer / _videoFadeTime);
            _videoTexture.color = newColor;

            if(_fadeTimer >= _videoFadeTime)
            {
                _videoTexture.enabled = false;
                _videoOff = true;
                GameManager.GameStarted = true;
            }
        }
    }

    private IEnumerator HideVideo(float hideTime)
    {
        yield return new WaitForSeconds(hideTime);
        _videoEnded = true;   
    }
}
