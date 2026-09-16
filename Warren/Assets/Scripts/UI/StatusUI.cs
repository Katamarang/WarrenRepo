using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatusUI : MonoBehaviour
{

    Dictionary<DamageType, GameObject> StatusImages = new Dictionary<DamageType, GameObject>();


    private void Awake()
    {
        Image[] statusImages = GetComponentsInChildren<Image>(true);

        StatusImages = new Dictionary<DamageType, GameObject>
        {
            {DamageType.Poison, statusImages[0].gameObject},
            {DamageType.Lightning, statusImages[1].gameObject},
            {DamageType.Fire, statusImages[2].gameObject},
        };
    }

    public void EnableStatusUI(DamageType damageType)
    {
        StatusImages[damageType].SetActive(true);
    }

    public void DisableStatusUI(DamageType damageType)
    {
        StatusImages[damageType].SetActive(false);
    }
}
