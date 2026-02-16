using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit;
using TMPro;

public class DisplayLabel : MonoBehaviour
{
    public Transform rayStartPoint; // 必須在 Inspector 拖入「右手控制器」物件
    public float rayLength = 5f;
    public MRUKAnchor.SceneLabels labelFilter;
    public TextMeshPro debugText; // 必須在 Inspector 拖入場景中的 TextMeshPro 物件

    void Update()
    {
        // 防呆機制：如果沒設定起始點或文字物件，就先不執行
        if (rayStartPoint == null || debugText == null) return;

        Ray ray = new Ray(rayStartPoint.position, rayStartPoint.forward);
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room != null)
        {
            MRUKAnchor anchor;
            RaycastHit hit;

            bool hasHit = room.Raycast(ray, rayLength, LabelFilter.FromEnum(labelFilter), out hit, out anchor);

            if (hasHit && anchor != null)
            {
                debugText.transform.position = hit.point;
                debugText.transform.rotation = Quaternion.LookRotation(-hit.normal);

                if (anchor.AnchorLabels.Count > 0)
                {
                    string label = anchor.AnchorLabels[0].ToString();
                    debugText.text = "ANCHOR : " + label;
                }
            }
        }
    }
}