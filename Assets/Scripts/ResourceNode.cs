using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public string displayName = "資源";
    public int amount = 1;
    private bool collected;

    public void RestoreActive(bool active)
    {
        collected = !active;
        gameObject.SetActive(active);
    }

    private void Update()
    {
        if (collected) return;
        transform.Rotate(0, 28f * Time.deltaTime, 0);
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && Vector3.Distance(player.transform.position, transform.position) < 2.4f &&
            (Input.GetKeyDown(KeyCode.E) || MobileControls.Pressed("interact")))
        {
            var survival = player.GetComponent<PlayerSurvival>();
            if (survival != null)
            {
                survival.AddResource(displayName, amount);
                collected = true;
                gameObject.SetActive(false);
                PrototypeHUD.Notify("已收集：" + displayName + " x" + amount);
            }
        }
    }
}