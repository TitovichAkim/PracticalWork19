using Unity.Cinemachine;
using UnityEngine;
using TMPro;
using static UnityEditor.Rendering.MaterialUpgrader;

public class Level_4_Manager : MonoBehaviour
{
    public PlayerInput playerInput;
    public GameObject startDialogObj;
    public GameObject cameraEffect;
    public float dialogTimer;
    public float lastDialogChange;
    public TMP_Text[] dialogTexts;
    public CinemachineCamera camera;
    public Transform playerTransform;
    public Transform trainingTransform;
    public BoxCollider2D swardCollider;
    public string[,] dialogStrings;
    private bool isDialog = false;
    private int dialogIndex = 0;
    
    private void Start ()
    {
        dialogStrings = new string[,]
        {
            { "Ээээй! Ты еще кто такой!?","" },
            { "","ТЫ! \n НЕ! \n ПРОЙДЕШЬ!" },
            { "А если я тебя убью???","" },
            { "","Что ты мне сделаешь? Ты даже мечом не можешь махать, потому что у тебя его в ножнах нет!" },
            { "А это, по-твоему, что?","" },
            { "","Бутафория, я всё знаю!" },
            { "","Тебе конец, мы тебя убьем! Осталось, только, придумать, как сдвинуться с места..." },
            { "Так, пока он не двигается, нужно найти оружие...","" },
            { "Где-то я видел меч! Но где?","" },
            { "А ты, случайно, не помнишь?","" },
            { "","" }

        };
        playerInput.canMove = true;
        playerInput.canJump = true;
        playerInput.canAttack = false;
    }

    public void Update ()
    {
        if (isDialog)
        {
            if (lastDialogChange <= Time.time - dialogTimer)
            {
                if (dialogIndex < dialogStrings.Length / 2)
                {
                    dialogTexts[0].text = dialogStrings[dialogIndex, 0];
                    dialogTexts[1].text = dialogStrings[dialogIndex, 1];

                    if(dialogIndex == 1 ||
                       dialogIndex == 3 ||
                       dialogIndex == 5 ||
                       dialogIndex == 6)
                    {
                        camera.Target.TrackingTarget = trainingTransform;
                    }
                    else
                    {
                        camera.Target.TrackingTarget = playerTransform;
                    }

                    dialogIndex++;
                    lastDialogChange = Time.time;
                }
                else
                {
                    EndDialog();
                }

            }
        }
    }

    public void StartDialog ()
    {
        lastDialogChange = Time.time - dialogTimer;
        isDialog = true;
        cameraEffect.SetActive(true);
    }
    public void EndDialog ()
    {
        isDialog = false;
        swardCollider.enabled = true;
        playerInput.manager.enabled = true;
        cameraEffect.SetActive(false);
        Destroy(startDialogObj);
    }

}
