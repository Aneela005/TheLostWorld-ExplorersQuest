using UnityEngine;

public class InteractableNPC : MonoBehaviour
{
    public string interactMessage = "Press E to Inspect / Talk";
    public string lockedMessage = "Solve previous clue first!";
    public string promptMessage = "Press E to Inspect / Talk";
    public string question = "Which animal in the jungle is a herbivore (eats only plants)?";
    public string[] options = new string[] { "Lion", "Deer", "Tiger", "Crocodile" };
    public int correctIndex = 1;
    public string hint = "Think of a gentle forest animal with antlers that eats grass.";
    public GameObject bridgeToUnlock;
    public GameObject objectToHideOnSolve;
    public int requiredStage = 0;
    public int advanceToStage = 1;
    public int questIndex = 0;
    public string nextMissionText = "";

    private Transform player;
    private bool isShowingPrompt = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (Time.timeScale == 0f || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= 5.0f)
        {
            if (!isShowingPrompt)
            {
                isShowingPrompt = true;
                string msg = !string.IsNullOrEmpty(interactMessage) ? interactMessage : promptMessage;
                GameManager.Instance.ShowInteractPrompt(true, msg);
            }
            if (Input.GetKeyDown(KeyCode.E))
            {
                isShowingPrompt = false;
                GameManager.Instance.ShowInteractPrompt(false);
                GameManager.Instance.OpenQuestion(question, options, correctIndex, hint, bridgeToUnlock);
                if (objectToHideOnSolve != null) objectToHideOnSolve.SetActive(false);
            }
        }
        else if (isShowingPrompt)
        {
            isShowingPrompt = false;
            GameManager.Instance.ShowInteractPrompt(false);
        }
    }
}
