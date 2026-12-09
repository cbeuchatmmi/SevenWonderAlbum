using System;
using System.Collections;
using UnityEngine;

public class TransitionPicture : MonoBehaviour
{
    [SerializeField] private GameObject pictureUI;
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private GameObject transitionCanvas;
    

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("LeftController")) 
        {
            Debug.Log("TransitionPicture started");
            StartCoroutine(TransitionUIPicture());
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("LeftController")) 
        {
            Debug.Log("TransitionPicture ended");
            StartCoroutine(TransitionUIPicture());
        }
    }

    private IEnumerator TransitionUIPicture()
    {
        transitionCanvas.SetActive(!transitionCanvas.activeSelf);
        transitionAnimator.SetTrigger("End");
        yield return new WaitForSeconds(1f);
        pictureUI.SetActive(!pictureUI.activeSelf);
        transitionAnimator.SetTrigger("Start");
        GameManager.Instance.SetGameState(pictureUI.activeSelf ? GameState.PICTURE : GameState.EXPLORING);
    }
}
