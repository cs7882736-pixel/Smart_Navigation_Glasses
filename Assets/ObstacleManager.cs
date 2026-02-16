using UnityEngine;
using Meta.XR.MRUtilityKit;

public class ObstacleManager : MonoBehaviour
{
    // 當模擬房間的家具進入你的感應圈時
    private void OnTriggerEnter(Collider other)
    {
        // 尋找該物體是否有 MRUK 的標籤資訊
        var anchor = other.GetComponentInParent<MRUKAnchor>();
        if (anchor != null)
        {
            // 擷取成功：這裡可以串接你的語音提示（例如：偵測到桌子）
            Debug.Log("<color=red>【感知系統】擷取到障礙物：</color>" + anchor.Label);
        }
    }

    // 當你走遠，家具離開感應圈時（自動丟棄）
    private void OnTriggerExit(Collider other)
    {
        var anchor = other.GetComponentInParent<MRUKAnchor>();
        if (anchor != null)
        {
            // 資源釋放：不再追蹤該物件
            Debug.Log("<color=green>【感知系統】離開障礙物，已釋放資源：</color>" + anchor.Label);
        }
    }
}