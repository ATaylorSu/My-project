using UnityEngine;
using UnityEngine.UI;

public class PopupCanvasController : MonoBehaviour
{
    // 主画布（包含主界面内容）
    public Canvas mainCanvas;
    // 次画布（弹出的对话框）
    public Canvas popupCanvas;
    // 主画布上触发弹窗的按钮
    public Button triggerPopupButton;
    // 次画布上关闭弹窗的按钮
    public Button closePopupButton;

    void Start()
    {
        // 初始状态下次画布隐藏
        popupCanvas.gameObject.SetActive(false);

        // 绑定按钮点击事件
        triggerPopupButton.onClick.AddListener(ShowPopupCanvas);
        closePopupButton.onClick.AddListener(HidePopupCanvas);
    }

    // 显示次画布（弹窗）
    void ShowPopupCanvas()
    {
        popupCanvas.gameObject.SetActive(true);
    }

    // 隐藏次画布，返回主画布
    void HidePopupCanvas()
    {
        popupCanvas.gameObject.SetActive(false);
    }
}