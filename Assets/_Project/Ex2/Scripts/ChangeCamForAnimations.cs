using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCamForAnimations : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera[] _virtualCameras;
    [SerializeField] private AnimationClip[] _clips;

    private void Start()
    {
        StartCoroutine(ChangeCamAndAnimations());
    }

    private IEnumerator ChangeCamAndAnimations()
    {
        while (true)
        {
            int currentIndex = 0;
            int highestPriority = 0;

            for (int i = 0; i < _virtualCameras.Length; i++)
            {
                if (_virtualCameras[i].Priority > highestPriority)
                {
                    highestPriority = _virtualCameras[i].Priority;
                    currentIndex = i;
                }
            }
            _virtualCameras[currentIndex].Priority = 0;
            int nextIndex = (currentIndex + 1) % _virtualCameras.Length;
            _virtualCameras[nextIndex].Priority = highestPriority;

            yield return new WaitForSeconds(_clips[currentIndex].length);
        }
    }
}
